using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Divine.Core;

namespace Divine.Persistence
{
    internal static class SnapshotGuard
    {
        private static string Digest(string id,string json,long time) =>
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes($"{id}|{time}|{json}")));

        public static void Backup(SqliteDatabase db,RoomSnapshot s,string json,long time)
        {
            db.Execute(@"INSERT OR REPLACE INTO room_backup VALUES($i,$j,$t,$d)",
                ("$i",s.Id),("$j",json),("$t",time),("$d",Digest(s.Id,json,time)));
            // A small, independent entry manifest is enough to return exactly paid tickets and armor.
            if(s.State!=MatchState.Funding && s.Payouts==null &&
               db.Scalar("SELECT 1 FROM room_entries WHERE id=$i AND complete=1",("$i",s.Id))!=null)return;
            var envelope=s with {Steps=0,Remaining=[],Now=s.Started>0?s.Started:s.Now};
            string data=JsonSerializer.Serialize(envelope);
            db.Execute("INSERT OR REPLACE INTO room_entries VALUES($i,$j,$t,$d,$c)",
                ("$i",s.Id),("$j",data),("$t",time),("$d",Digest(s.Id,data,time)),("$c",s.Paid.Length==4));
        }

        internal static RoomSnapshot ForProof(SqliteDatabase db,string id)
        {
            var row=db.Query(@"SELECT s.id,s.snapshot,s.saved_at,b.checksum
                FROM room_snapshots s JOIN room_backup b ON s.id=b.id
                WHERE s.id=$i AND s.snapshot=b.snapshot AND s.saved_at=b.saved_at",("$i",id)).SingleOrDefault();
            return row!=null && row[3] is string digest && ReadOne(id,row,1,digest) is RoomSnapshot result
                ? result : throw new InvalidDataException("SNAPSHOT_MISMATCH");
        }

        public static IEnumerable<(RoomSnapshot Snapshot,long Saved)> Read(SqliteDatabase db)
        {
            var rows=db.Query(@"SELECT s.id,s.snapshot,s.saved_at,b.snapshot,b.saved_at,b.checksum,
                e.snapshot,e.saved_at,e.checksum FROM room_snapshots s LEFT JOIN room_backup b ON b.id=s.id
                LEFT JOIN room_entries e ON e.id=s.id ORDER BY s.rowid");
            foreach(var row in rows)
            {
                string id=(string)row[0]!;
                var primary=ReadOne(id,row,1,row[5] as string);
                var entry=ReadOne(id,row,6,row[8] as string);
                if(primary!=null){yield return (EntryPrices(primary,entry),(long)row[2]!);continue;}
                var backup=ReadOne(id,row,3,row[5] as string);
                if(backup!=null){
                    Restore(db,backup,(string)row[3]!, (long)row[4]!,"CHECKSUM_REPAIRED");
                    yield return (EntryPrices(backup,entry),(long)row[4]!);continue;
                }
                var manifest=entry;
                if(manifest!=null){
                    Restore(db,manifest,(string)row[6]!, (long)row[7]!,"ENTRY_MANIFEST");
                    // Force verified cancellation before any new simulation. A closed room only restores its result.
                    yield return (manifest,manifest.Payouts==null?-1L:(long)row[7]!);continue;
                }
                db.Execute(@"UPDATE room_snapshots SET recovery='MISSING_FINANCIAL_EVIDENCE' WHERE id=$i",("$i",id));
                db.Execute(@"UPDATE chain_rooms SET status='held',reason='MISSING_FINANCIAL_EVIDENCE'
                    WHERE id=$i AND status!='confirmed'",("$i",id));
                db.Execute("INSERT INTO chain_alerts(match_id,created,detail) VALUES($i,unixepoch(),'MISSING_FINANCIAL_EVIDENCE')",
                    ("$i",id));
            }
        }

        // Early snapshots shared the live armor array. Recover the paid slots from the independent entry manifest.
        private static RoomSnapshot EntryPrices(RoomSnapshot state,RoomSnapshot? paid)
        {
            if(paid==null||state.Paid.Length!=4||state.Created!=paid.Created||state.Mode!=paid.Mode||
                !state.Roster.SequenceEqual(paid.Roster)||!state.Paid.SequenceEqual(paid.Paid))return state;
            return state with {Pieces=paid.Pieces};
        }

        private static void Restore(SqliteDatabase db,RoomSnapshot r,string json,long saved,string why) =>
            db.Execute(@"UPDATE room_snapshots SET snapshot=$j,saved_at=$t,state=$s,mode=$m,recovery=$r WHERE id=$i",
                ("$j",json),("$t",saved),("$s",r.State.ToString()),("$m",r.Mode),("$r",why),("$i",r.Id));

        private static RoomSnapshot? ReadOne(string id,object?[] row,int col,string? digest)
        {
            if(row[col] is not string data||row[col+1] is not long at)return null;
            if(digest!=null && Digest(id,data,at)!=digest)return null;
            try{
                var snapshot=JsonSerializer.Deserialize<RoomSnapshot>(data);
                if(snapshot?.Id!=id||snapshot.Roster is not {Length:4}||snapshot.Roster.Distinct().Count()!=4||
                    snapshot.Champions is not {Length:4}||snapshot.Pieces is not {Length:4}||
                    snapshot.Pieces.Any(p=>p is not {Length:3})||snapshot.Paid==null||snapshot.Locked==null||
                    snapshot.Bots==null||snapshot.Remaining==null||snapshot.Places==null||snapshot.Out==null||
                    snapshot.Standings==null)return null;
                return snapshot;
            }catch(JsonException){return null;}
        }
    }
}

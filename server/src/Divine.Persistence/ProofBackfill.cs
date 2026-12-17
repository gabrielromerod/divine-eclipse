using System.Text.Json;
using Divine.Core;

namespace Divine.Persistence
{
    internal static class ProofBackfill
    {
        // Run once during adoption. Never regenerate witnesses after an integrity check fails.
        public static void Run(SqliteDatabase db)
        {
            foreach(var row in db.Query(@"SELECT match_id,seq,event_id,type,entries FROM ledger_events ORDER BY match_id,seq"))
            {
                var moves=JsonSerializer.Deserialize<List<LedgerEntry>>((string)row[4]!)!;
                var witnessed=EventProof.From(new LedgerEvent((string)row[2]!, (string)row[3]!,moves));
                db.Execute("INSERT INTO ledger_witness VALUES($m,$s,$e,$d)",("$m",row[0]),("$s",row[1]),
                    ("$e",witnessed.Id),("$d",witnessed.Digest));
            }
            foreach(var row in db.Query("SELECT snapshot,saved_at FROM room_snapshots"))
            {
                try{
                    var state=JsonSerializer.Deserialize<RoomSnapshot>((string)row[0]!);
                    if(state!=null)SnapshotGuard.Backup(db,state,(string)row[0]!, (long)row[1]!);
                }catch(JsonException){ /* Startup will isolate this room. */ }
            }
        }
    }
}

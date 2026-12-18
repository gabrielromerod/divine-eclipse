using System.Text.Json;
using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>All writes share the SQL transaction used by custody, the ledger and history.</summary>
    public sealed class MatchStore(SqliteDatabase db)
    {
        public int NextAfter => Convert.ToInt32(db.Scalar(@"SELECT COALESCE(MAX(CAST(SUBSTR(id,2) AS INTEGER)),0)
            FROM (SELECT id FROM room_snapshots UNION SELECT id FROM matches UNION SELECT match_id AS id FROM ledger_events)"));

        public IEnumerable<(RoomSnapshot Snapshot, long Saved)> All()=>SnapshotGuard.Read(db);

        // A provisional outcome can exist before verification admits it to player statistics.
        public long EndedAt(string id) => Convert.ToInt64(db.Scalar(
            @"SELECT COALESCE((SELECT ended_at FROM matches WHERE id=$i),
                (SELECT saved_at FROM room_snapshots WHERE id=$i AND state IN ('Settled','Cancelled')),0)", ("$i",id)));

        public void Bind(MatchEntry e)
        {
            db.Execute("INSERT OR IGNORE INTO room_modes(id,mode,difficulty) VALUES($id,$m,$d)",
                ("$id", e.Id), ("$m", e.Mode), ("$d", e.Difficulty));
            if (Mode(e.Id) != e.Mode || Difficulty(e.Id) != e.Difficulty) throw new InvalidOperationException("MODE_MISMATCH");
        }

        public void SaveBot(MatchEntry e, string bot) =>
            db.Execute(@"INSERT INTO bot_seats VALUES($id,$w,$d,$a,$r) ON CONFLICT(match_id,wallet)
                DO UPDATE SET stake=excluded.stake, reason=excluded.reason WHERE bot_seats.reason!=excluded.reason",
                ("$id", e.Id), ("$w", bot), ("$d", e.Difficulty), ("$a", e.Match.StakeOf(bot)), ("$r", e.StakeReasons[bot]));

        public void LogDecision(string id,long step,int seat,string level,string role,string intent,int target,int slot,
            float x,float z,float health) =>
            db.Execute("INSERT OR IGNORE INTO bot_decisions VALUES($id,$n,$s,$d,$r,$i,$t,$a,$x,$z,$h)",
                ("$id",id),("$n",step),("$s",seat),("$d",level),("$r",role),("$i",intent),("$t",target),("$a",slot),
                ("$x",x),("$z",z),("$h",health));

        public string Mode(string id) =>
            db.Scalar("SELECT mode FROM room_modes WHERE id=$i", ("$i", id)) as string ?? throw new InvalidOperationException("UNKNOWN_MODE");
        public string Difficulty(string id) =>
            db.Scalar("SELECT difficulty FROM room_modes WHERE id=$i", ("$i", id)) as string ?? "normal";

        public Dictionary<string,string> Stakes(string id) =>
            db.Query("SELECT wallet,reason FROM bot_seats WHERE match_id=$i", ("$i", id))
                .ToDictionary(r => (string)r[0]!, r => (string)r[1]!);

        public void Save(RoomSnapshot state, long actual, string? recovery = null)
        {
            string json=JsonSerializer.Serialize(state);
            int changed=db.Execute(@"INSERT INTO room_snapshots(id,state,mode,snapshot,saved_at,recovery) VALUES($i,$s,$m,$j,$t,$r)
                ON CONFLICT(id) DO UPDATE SET state=excluded.state, snapshot=excluded.snapshot, saved_at=excluded.saved_at,
                recovery=COALESCE(excluded.recovery,room_snapshots.recovery) WHERE room_snapshots.mode=excluded.mode
                AND (room_snapshots.snapshot!=excluded.snapshot OR room_snapshots.saved_at!=excluded.saved_at OR $r IS NOT NULL)",
                ("$i", state.Id), ("$m", state.Mode), ("$s", state.State.ToString()), ("$j", json),
                ("$t", actual), ("$r", recovery));
            if(changed>0)SnapshotGuard.Backup(db,state,json,actual);
        }

        public void Append(string id, long step, long time, string wallet, string kind, string payload) =>
            db.Execute(@"INSERT INTO room_actions(match_id,step,time,actor,kind,payload) VALUES($id,$n,$t,$w,$k,$p)",
                ("$id", id), ("$n", step), ("$t", time), ("$w", wallet), ("$k", kind), ("$p", payload));

        public IEnumerable<(long Step, long Time, string Wallet, string Kind, string Args)> Actions(string id) =>
            db.Query("SELECT step,time,actor,kind,payload FROM room_actions WHERE match_id=$id ORDER BY seq", ("$id", id))
                .Select(r => ((long)r[0]!, (long)r[1]!, (string)r[2]!, (string)r[3]!, (string)r[4]!));

        public T Atomic<T>(Func<T> operation) => db.InTransaction(operation);
    }
}

namespace Divine.Persistence
{
    internal static class ProofSchema
    {
        public const string Create = @"
CREATE TABLE chain_rooms (
  id TEXT PRIMARY KEY, room_key TEXT UNIQUE NOT NULL, mode TEXT NOT NULL CHECK(mode IN ('solana','simulated')),
  status TEXT NOT NULL DEFAULT 'pending', reason TEXT NOT NULL DEFAULT '', first_failure INTEGER,
  retry_at INTEGER NOT NULL DEFAULT 0, failures INTEGER NOT NULL DEFAULT 0,
  room_address TEXT NOT NULL DEFAULT '', ledger_address TEXT NOT NULL DEFAULT '',
  anchor_seq INTEGER NOT NULL DEFAULT 0, anchor_root TEXT NOT NULL DEFAULT '',
  cancel_requested INTEGER NOT NULL DEFAULT 0, version INTEGER NOT NULL DEFAULT 0);
CREATE TABLE chain_jobs (
  match_id TEXT NOT NULL REFERENCES chain_rooms(id), op_id TEXT NOT NULL, kind TEXT NOT NULL,
  body TEXT NOT NULL, state TEXT NOT NULL, wire TEXT NOT NULL DEFAULT '', signature TEXT NOT NULL DEFAULT '',
  valid_height INTEGER NOT NULL DEFAULT 0, base_signature TEXT NOT NULL DEFAULT '',
  changed INTEGER NOT NULL, PRIMARY KEY(match_id, op_id));
CREATE TABLE chain_attempts (
  signature TEXT PRIMARY KEY, match_id TEXT NOT NULL, op_id TEXT NOT NULL,
  height INTEGER NOT NULL, status TEXT NOT NULL, created INTEGER NOT NULL, updated INTEGER NOT NULL);
CREATE TABLE chain_alerts (
  id INTEGER PRIMARY KEY, match_id TEXT NOT NULL, created INTEGER NOT NULL, detail TEXT NOT NULL);
CREATE TABLE chain_quotes (
  match_id TEXT NOT NULL, seat INTEGER NOT NULL, wallet TEXT NOT NULL, amount INTEGER NOT NULL,
  PRIMARY KEY(match_id,seat), UNIQUE(match_id,wallet));
CREATE TABLE chain_checkpoints (
  match_id TEXT NOT NULL, number INTEGER NOT NULL, elapsed INTEGER NOT NULL, events INTEGER NOT NULL,
  PRIMARY KEY(match_id,number));
CREATE TABLE ledger_witness (
  match_id TEXT NOT NULL, seq INTEGER NOT NULL, event_id TEXT NOT NULL, digest TEXT NOT NULL,
  PRIMARY KEY(match_id,seq), UNIQUE(match_id,event_id));
CREATE TABLE room_entries (
  id TEXT PRIMARY KEY, snapshot TEXT NOT NULL, saved_at INTEGER NOT NULL, checksum TEXT NOT NULL, complete INTEGER NOT NULL);
CREATE TABLE room_backup (
  id TEXT PRIMARY KEY, snapshot TEXT NOT NULL, saved_at INTEGER NOT NULL, checksum TEXT NOT NULL);
ALTER TABLE chain_transfers ADD COLUMN transfer_id TEXT;
UPDATE chain_transfers SET transfer_id=match_id||':payout:'||wallet;
CREATE UNIQUE INDEX unique_transfer ON chain_transfers(transfer_id);
CREATE INDEX proof_due ON chain_rooms(status,retry_at);
CREATE INDEX attempts_by_room ON chain_attempts(match_id,op_id);
CREATE INDEX jobs_by_action ON chain_jobs(match_id,state);";
    }
}

use super::*;

fn fixture(simulated: bool) -> (Room, Journal) {
    let mut room = Room::try_deserialize_unchecked(&mut &[0u8; Room::INIT_SPACE + 8][..]).unwrap();
    room.id = [123; 32];
    room.simulated = simulated;
    room.players = core::array::from_fn(|i| Pubkey::new_from_array([i as u8 + 1; 32]));
    room.validator = DEVNET_US;
    let log = Journal {
        room: Pubkey::default(),
        simulated,
        validator: DEVNET_US,
        sequence: 0,
        root: initial(&room.id, simulated),
        index: 0,
        sealed: false,
    };
    (room, log)
}

#[test]
fn ticket_binding_and_replay() {
    let (mut r, _) = fixture(false);
    let wallet = r.players[0];
    assert!(r.receipt(1, wallet, 2_000_000, 10, 20).is_err());
    assert!(r.receipt(0, wallet, 2_000_000, 21, 20).is_err());
    assert!(r.receipt(0, wallet, 2_000_000, 20, 20).is_ok());
    assert!(r.receipt(0, wallet, 2_000_000, 20, 20).is_err());
    assert_eq!(r.received, [2_000_000, 0, 0, 0]);
    r.delegated = true;
    assert!(r.receipt(1, r.players[1], 2_000_000, 20, 20).is_err());
}

#[test]
fn all_valid_loadouts() {
    let tiers = [0, 1, 3, 5];
    for stake in 0..=16 {
        let valid = tiers.iter().any(|a| {
            tiers
                .iter()
                .any(|b| tiers.iter().any(|c| a + b + c == stake))
        });
        let (mut r, _) = fixture(false);
        assert_eq!(
            r.receipt(0, r.players[0], (stake + 2) * 1_000_000, 0, 1)
                .is_ok(),
            valid
        );
    }
}

#[test]
fn simulated_funds_are_forbidden() {
    let (mut r, mut j) = fixture(true);
    assert!(r.receipt(0, r.players[0], 2_000_000, 1, 1).is_err());
    r.delegated = true;
    j.sealed = true;
    assert!(r.close_out(&j, 0, j.root, [1, 0, 0, 0], 0, true).is_err());
    r.close_out(&j, 0, j.root, [0; 4], 0, true).unwrap();
}

#[test]
fn mode_identity_and_event_payload_are_committed_in_order() {
    let (_, mut a) = fixture(false);
    let (_, mut b) = fixture(false);
    assert_ne!(a.root, fixture(true).1.root);
    let rows = [EventRow {
        id: "m1:join:1".into(),
        digest: [9; 32],
    }];
    let empty = a.root;
    a.append(0, empty, &rows).unwrap();
    assert!(a.append(0, empty, &rows).is_err());
    assert!(a.append(1, empty, &rows).is_err());
    b.append(
        0,
        empty,
        &[EventRow {
            id: rows[0].id.clone(),
            digest: [8; 32],
        }],
    )
    .unwrap();
    assert_ne!(a.root, b.root);
    assert_eq!(a.sequence, 1);
    a.sealed = true;
    assert!(a.append(1, a.root, &rows).is_err());
}

#[test]
fn settle_only_after_return_with_the_right_amount_once() {
    let (mut r, mut j) = fixture(false);
    r.received = [2_000_000; 4];
    r.delegated = true;
    j.sequence = 45;
    let amounts = [3_000_000, 1_000_000, 2_000_000, 1_200_000];
    let root = j.root;
    assert!(r.close_out(&j, 45, root, amounts, 800_000, false).is_err());
    j.sealed = true;
    assert!(r.close_out(&j, 44, root, amounts, 800_000, false).is_err());
    assert!(r
        .close_out(&j, 45, [1; 32], amounts, 800_000, false)
        .is_err());
    assert!(r.close_out(&j, 45, root, amounts, 800_001, false).is_err());
    r.close_out(&j, 45, root, amounts, 800_000, false).unwrap();
    assert!(r.close_out(&j, 45, root, amounts, 800_000, true).is_err());
}

#[test]
fn partial_room_refunds_paid_seats_only() {
    let (mut r, mut j) = fixture(false);
    r.received[2] = 2_000_000;
    r.delegated = true;
    j.sealed = true;
    j.sequence = 2;
    assert!(r
        .close_out(&j, 2, j.root, [2_000_000, 0, 0, 0], 0, true)
        .is_err());
    assert!(r.close_out(&j, 2, j.root, r.received, 0, false).is_err());
    r.close_out(&j, 2, j.root, r.received, 0, true).unwrap();
    assert!(r.cancelled);
}

#[test]
fn cancellation_refunds_every_deposit_with_no_reserve() {
    let (mut r, mut j) = fixture(false);
    r.received = [5_000_000, 2_000_000, 0, 3_000_000];
    r.delegated = true;
    j.sealed = true;
    j.sequence = 8;
    j.index = 2;
    let shift = [4_999_999, 2_000_001, 0, 3_000_000];
    let fee = [4_999_999, 2_000_000, 0, 3_000_000];
    assert!(r.close_out(&j, 8, j.root, shift, 0, true).is_err());
    assert!(r.close_out(&j, 8, j.root, fee, 1, true).is_err());
    assert!(!r.closed);
    r.close_out(&j, 8, j.root, r.received, 0, true).unwrap();
    assert!(r.closed && r.cancelled);
    assert_eq!(r.received, r.amounts);
    assert_eq!(r.reserve, 0);
    assert!(r.close_out(&j, 8, j.root, r.received, 0, true).is_err());
}

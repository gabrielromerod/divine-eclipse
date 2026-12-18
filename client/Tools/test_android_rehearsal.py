"""Exercise the physical QA helpers without accessing ADB or running OCR."""
import threading
from unittest import TestCase
from unittest.mock import patch, Mock

from android_training import advance, control
from android_relay import UsbRelay, outage


class TrainingGuardTests(TestCase):
    def test_unrecognized_screen_never_triggers_input(self):
        self.assertIsNone(control(b"invalid", 1))
        self.assertIsNone(control(b"\x89PNG" + bytes(22), 1))
        self.assertIsNone(control(b"\x89PNG" + bytes(22), 23))

    @patch("android_training.sleep")
    @patch("android_training.control", return_value=None)
    def test_wait_for_matching_screen_or_stop(self, recognize, _):
        device = Mock()
        advance(device, lambda label: b"frame", [6,7])
        self.assertEqual(recognize.call_count, 4)
        self.assertTrue(all(c.args[1]==6 for c in recognize.call_args_list))
        device.shell.assert_not_called()

    @patch("android_training.control", return_value=(240,330))
    def test_check_focus_again_before_tap(self, _):
        device = Mock()
        device.focus.side_effect = [True,False]
        advance(device, lambda label: b"frame", [6])
        device.shell.assert_not_called()


class RelayTests(TestCase):
    def test_delay_is_consumed_once_and_expires(self):
        relay = object.__new__(UsbRelay)
        relay._delay_lock = threading.Lock()
        relay._expiry = 0
        with patch('android_relay.monotonic', return_value=99):
            self.assertFalse(relay.take_delay())
            relay.delay_next_response()
            self.assertTrue(relay.take_delay())
            self.assertFalse(relay.take_delay())
            relay.delay_next_response()
        with patch('android_relay.monotonic', return_value=105):
            self.assertFalse(relay.take_delay())

    def test_game_only_rehearsal_restores_relay_on_exception(self):
        device,relay = Mock(),Mock()
        with self.assertRaises(RuntimeError):
            with outage(device,relay):
                raise RuntimeError("disconnect")
        relay.interrupt.assert_called_once()
        relay.restore.assert_called_once()
        device.shell.assert_called_once_with("settings get global airplane_mode_on")

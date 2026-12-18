"""No phone or network calls. Test that D04 cannot exercise the USB rehearsal."""
from unittest import TestCase
from unittest.mock import Mock, patch
from android_relay import outage, secure_gateway
from android_target import Device
from android_run import use_gateway, allow_outage, enter_endpoint


class PhoneNetworkTest(TestCase):
    @patch("android_run.secure_gateway")
    def test_remote_rehearsal_cannot_toggle_radios(self, verify):
        origin="https://lab.trycloudflare.com"
        self.assertTrue(use_gateway(Mock(target="handset",secure_origin=origin)))
        verify.assert_called_once_with(origin)
        self.assertFalse(allow_outage("handset",True,None))
        self.assertFalse(allow_outage("handset",True,Mock()))
        self.assertTrue(allow_outage("D04",True,None))
        self.assertFalse(allow_outage("D04",True,Mock()))
        self.assertFalse(use_gateway(Mock(target="handset",secure_origin=None)))
        self.assertTrue(allow_outage("handset",False,Mock()))
        for label in ["virtual","D01","D02","D03","D05","D06","baseline"]:
            with self.assertRaises(RuntimeError):
                use_gateway(Mock(target=label,secure_origin=origin))

    def device(self):
        device = Mock(virtual=False)
        device.focus.return_value = True
        device.mapped.return_value = False
        self.state = "0"
        def shell(cmd):
            if cmd=="cmd connectivity airplane-mode enable":
                self.state = "1"
            elif cmd=="cmd connectivity airplane-mode disable":
                self.state = "0"
            elif cmd=="settings get global airplane_mode_on":
                return self.state
            return "1"
        device.shell.side_effect = shell
        return device

    def test_loopback_only_for_local_handset_with_owned_relay(self):
        d = self.device()
        args = Mock(target="handset",secure_origin=None)
        relay = Mock(port=31000)
        with self.assertRaises(RuntimeError):
            enter_endpoint(d,args,False,relay)
        d.mapped.return_value = True
        for target in ("D04","D01","virtual","baseline"):
            with self.assertRaises(RuntimeError):
                enter_endpoint(d,Mock(target=target),False,relay)
        with self.assertRaises(RuntimeError):
            enter_endpoint(d,args,False,None)
        d.shell.assert_not_called()
        enter_endpoint(d,args,False,relay)
        d.mapped.assert_called_with(31000)
        d.shell.assert_called_with("input text http://127.0.0.1:5199")

    def test_endpoint_aborts_on_focus_change(self):
        d = self.device()
        d.focus.side_effect = [True,False]
        d.mapped.return_value = True
        with self.assertRaisesRegex(RuntimeError,"Focus changed"):
            enter_endpoint(d,Mock(target="handset",secure_origin=None),False,Mock(port=31000))
        d.shell.assert_called_once_with("input keyevent KEYCODE_MOVE_END")

    def test_restore_after_capture_stops(self):
        d = self.device()
        with self.assertRaisesRegex(RuntimeError,"interrupted"):
            with outage(d,None,airplane=True):
                self.assertEqual(self.state,"1")
                raise RuntimeError("interrupted")
        self.assertEqual(self.state,"0")
        d.mapped.assert_called_once_with(None)

    def test_no_cut_on_usb_virtual_background_or_preexisting_airplane_mode(self):
        for choice in ("relay","mapped","virtual","focus","airplane"):
            d = self.device()
            d.virtual = choice=="virtual"
            d.mapped.return_value = choice=="mapped"
            d.focus.return_value = choice!="focus"
            self.state = "1" if choice=="airplane" else "0"
            with self.assertRaises(ValueError):
                with outage(d,Mock() if choice=="relay" else None,airplane=True):
                    self.fail()
            self.assertFalse(any("cmd connectivity" in str(c) for c in d.shell.call_args_list))

    def test_no_forwarding_or_replacement(self):
        device = object.__new__(Device)
        device.virtual = False
        device.shell = lambda cmd: "AC powered: true" if cmd=="dumpsys battery" else "0"
        device.call = Mock(return_value="")
        with device.connected(None):
            with self.assertRaises(RuntimeError):
                device.reverse(None)
        device.call.assert_called_once_with("reverse","--list")
        device.call.return_value = "host-1 tcp:5199 tcp:5199"
        with self.assertRaises(RuntimeError):
            with device.connected(None):
                self.fail()

    @patch("http.client.HTTPSConnection")
    def test_no_bearer_redirect_or_local_target(self, connector):
        for origin in [None,"http://127.0.0.1","https://x.trycloudflare.com/?secret",
                       "https://abc.trycloudflare.com.example.com","https://user@host.trycloudflare.com"]:
            with self.assertRaises(ValueError):
                secure_gateway(origin)
        connector.assert_not_called()
        response = connector.return_value.getresponse.return_value
        good = "https://lab.trycloudflare.com"
        response.status = 302
        with self.assertRaises(RuntimeError):
            secure_gateway(good)
        response.status = 200
        response.read.return_value = b'{"modes":["solana"]}'
        with self.assertRaises(RuntimeError):
            secure_gateway(good)
        response.read.return_value = b'{"modes":["simulated"],"ticket":2000000,"rulesVersion":"2026-12-17-online"}'
        secure_gateway(good)
        connector.return_value.request.assert_called_with("GET","/config")

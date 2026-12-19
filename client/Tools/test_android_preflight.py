"""Offline admission tests. Never open ADB, read wallet state or send a transaction."""
from pathlib import Path
from types import SimpleNamespace
from unittest import TestCase
from unittest.mock import Mock, patch
from android_preflight import RULES, read_config, check_admission
from android_run import run, use_gateway, enter_endpoint, ALIASES

PIN = dict(program="program", treasury="treasury", mint="mint")
LOCAL = dict(RULES, ledger="magicblock", modes=["simulated"], program="",
             cluster=None, treasury=None, mint=None)
DUAL = dict(RULES, ledger="magicblock", modes=["simulated","solana"], cluster="devnet", **PIN)


class AdmissionTests(TestCase):
    def setUp(self):
        self.policy = patch("android_preflight.admission_policy").start()
        self.addCleanup(patch.stopall)
        self.policy.side_effect = lambda slot: dict(PIN, mode=(
            "solana" if slot in {"D01","D02","D06"} else "simulated"))

    @patch("android_preflight.read_config")
    @patch("android_run.Device")
    def test_reject_local_ledger_before_adb(self, device, config):
        config.return_value = dict(LOCAL,ledger="local")
        args = SimpleNamespace(target="D03", secure_origin=None, folder=Path("/tmp")/"uncreated-demo-evidence")
        with self.assertRaisesRegex(RuntimeError,"MagicBlock"):
            run(args)
        device.assert_not_called()
        self.policy.assert_not_called()

    @patch("android_preflight.read_config")
    def test_admit_only_scenario_mode_with_safe_capture(self, read):
        read.return_value = dict(DUAL, unexpected="not for logs")
        for slot in ("D01","D02","D03","D05","D06"):
            info = {}
            self.assertFalse(use_gateway(SimpleNamespace(target=slot,secure_origin=None),info))
            expected = "simulated" if slot in ("D03","D05") else "solana"
            self.assertEqual(info,{"admission":dict(RULES,mode=expected,program="program",ledger="magicblock")})
            self.assertEqual(slot in ALIASES,expected=="simulated")
        read.return_value = LOCAL
        for slot in ("D01","D02","D06"):
            with self.assertRaisesRegex(RuntimeError,"mode"):
                check_admission(slot,None)

    def test_pins_and_shape_even_for_simulated_on_dual_server(self):
        self.assertEqual(check_admission("D04",LOCAL)["mode"],"simulated")
        for key in ("cluster","program","treasury","mint"):
            for obj in (LOCAL,DUAL):
                with self.assertRaises(RuntimeError):
                    check_admission("D04",dict(obj,**{key:"other"}))
        for modes in ("simulated",["simulated","unknown"],["solana"],["simulated","simulated"],[]):
            with self.assertRaises(RuntimeError):
                check_admission("D04",dict(DUAL,modes=modes))

    def test_rule_drift_and_floats(self):
        for field,value in RULES.items():
            for other in (None,float(value) if type(value) is int else "future",0):
                with self.assertRaisesRegex(RuntimeError,"rules"):
                    check_admission("D04",dict(LOCAL,**{field:other}))

    @patch("android_run.secure_gateway")
    def test_remote_rechecked_before_input(self, gateway):
        args = SimpleNamespace(target="D04",secure_origin="https://lab.trycloudflare.com")
        device = Mock()
        device.mapped.return_value = False
        gateway.side_effect = (LOCAL, dict(LOCAL,ledger="local"))
        self.assertTrue(use_gateway(args))
        with self.assertRaisesRegex(RuntimeError,"MagicBlock"):
            enter_endpoint(device,args,True,None)
        device.shell.assert_not_called()
        self.assertEqual(gateway.call_count,2)

    @patch("android_preflight.read_config")
    def test_direct_route_needs_exact_port(self, read):
        read.return_value = LOCAL
        args = SimpleNamespace(target="D05",secure_origin=None)
        device = Mock()
        device.mapped.return_value = False
        with self.assertRaises(RuntimeError):
            enter_endpoint(device,args,False,None)
        device.shell.assert_not_called()
        device.mapped.return_value = True
        enter_endpoint(device,args,False,None)
        device.mapped.assert_called_with(5199)
        device.shell.assert_called_with("input text http://127.0.0.1:5199")

    def test_config_fails_closed_and_does_not_echo_input(self):
        for raw in (b"x"*65537,b"INVALID",b'{"ledger":"local","ledger":"magicblock"}',
                    b'{"modes":"simulated","rulesVersion":"2026-12-17-online","ticket":2000000}',b'[]'):
            conn = Mock()
            response = conn.getresponse.return_value
            response.status = 200
            response.read.return_value = raw
            with self.assertRaises(RuntimeError) as result:
                read_config(conn)
            self.assertNotIn("INVALID",str(result.exception))
            conn.request.assert_called_once_with("GET","/config")
            conn.close.assert_called_once()

"""Smoke tests for the noninteractive Android device guard. No USB access."""
from unittest import TestCase
from android_target import Device, PACKAGE


class GuardTest(TestCase):
    def test_ignore_other_apps(self):
        d = object.__new__(Device)
        d.shell = lambda cmd: "mCurrentFocus=Window{c U0 other.app/Activity}"
        self.assertFalse(d.focus())
        d.shell = lambda cmd: "mCurrentFocus=Window{c U0 "+PACKAGE+"/Activity}"
        self.assertTrue(d.focus())
        d.shell = lambda cmd: "mCurrentFocus=Window{c u0 fake."+PACKAGE+"/Activity}"
        self.assertFalse(d.focus())

    def test_reverse_after_build(self):
        d = object.__new__(Device)
        d.virtual = True
        calls = []
        d.shell = lambda cmd: "0"
        ports = ["host-1 tcp:5200 tcp:5199"]
        def command(*args):
            calls.append(args)
            if "--list" in args:
                return "\n".join(ports)
            if "--no-rebind" in args:
                ports.append("host-1 tcp:5199 tcp:5199")
            if "--remove" in args:
                ports.pop()
        d.call = command
        with d.connected():
            self.assertTrue(d.mapped())
            ports.pop()
            self.assertFalse(d.mapped())
            self.assertTrue(d.reverse())
        self.assertEqual(len(ports),1)
        self.assertEqual(sum("--no-rebind" in it for it in calls),2)
        self.assertEqual(sum("--remove" in it for it in calls),1)

    def test_preserve_port_owners(self):
        d = object.__new__(Device)
        d.call = lambda *args: "host-16 tcp:5199 tcp:5300"
        with self.assertRaises(RuntimeError):
            d.reverse()
        d.call = lambda *args: "host-16 tcp:5199 tcp:5199"
        self.assertFalse(d.reverse())

    def test_only_read_package_digest(self):
        d = object.__new__(Device)
        d.shell = lambda cmd: "package:/system/unexpected"
        with self.assertRaises(RuntimeError):
            d.installed()
        d.shell = lambda cmd: "package:/data/app/scope/exact/base.apk" if cmd.startswith("pm ") else "abcd base.apk"
        self.assertEqual(d.installed(), "abcd")

    def test_wired_huawei_reports_ac_and_restores_the_original_setting(self):
        d = object.__new__(Device)
        d.virtual = False
        d.reverse = lambda port: False
        for supply in ("USB", "AC", "Wireless"):
            writes = []
            def shell(cmd):
                if "dumpsys" in cmd:
                    return "    "+supply+" powered: true\n    status: 5"
                if "get global" in cmd:
                    return "4"
                writes.append(cmd)
            d.shell = shell
            rejected = supply == "Wireless"
            with self.assertRaises(RuntimeError):
                with d.connected():
                    self.assertFalse(rejected)
                    raise RuntimeError("Interruption")
            self.assertTrue(writes[-1].endswith(" 4"))
            self.assertEqual(any(c.endswith(" 7") for c in writes), not rejected)

"""Cut only this USB game's connections. Removing a reverse mapping alone can leave sockets open."""
import select
import socket
import socketserver
import threading
from time import sleep, monotonic
from contextlib import contextmanager


class Forward(socketserver.BaseRequestHandler):
    def handle(self):
        target = self.server
        current = target.generation
        if target.blocked:
            return
        try:
            with socket.create_connection(("127.0.0.1", 5199), 3) as peer:
                self.request.settimeout(5)
                peer.settimeout(5)
                while not target.blocked and current == target.generation:
                    for active in select.select((self.request, peer), (), (), 0.1)[0]:
                        block = active.recv(65536)
                        if not block:
                            return
                        if active is peer and target.take_delay():
                            sleep(1.5)
                            if target.blocked or current != target.generation:
                                return
                        (peer if active is self.request else self.request).sendall(block)
        except OSError:
            return


class UsbRelay(socketserver.ThreadingTCPServer):
    daemon_threads = True
    blocked = False
    generation = 0

    def __init__(self):
        super().__init__(("127.0.0.1", 0), Forward)
        self.port = self.server_address[1]
        self._delay_lock = threading.Lock()
        self._expiry = 0
        self.worker = threading.Thread(target=self.serve_forever, daemon=True)
        self.worker.start()

    def delay_next_response(self):
        """Simulate one slow response on an unsigned, pre-queue handset rehearsal."""
        with self._delay_lock:
            self._expiry = monotonic() + 6

    def take_delay(self):
        with self._delay_lock:
            expiry, self._expiry = self._expiry, 0
            return monotonic() < expiry

    def interrupt(self):
        self.blocked = True
        self.generation += 1

    def restore(self):
        self.blocked = False

    def close(self):
        self.interrupt()
        self.shutdown()
        self.worker.join(2)
        self.server_close()


def secure_gateway(origin):
    """Check the configured player gateway. Do not send a bearer or follow a redirect."""
    import http.client
    import json
    import re
    if not isinstance(origin,str) or not re.fullmatch(r"https://[a-z0-9-]{1,63}\.trycloudflare\.com",origin):
        raise ValueError("Use the current HTTPS player gateway")
    conn = http.client.HTTPSConnection(origin[8:], timeout=6)
    try:
        conn.request("GET", "/config")
        response = conn.getresponse()
        if response.status!=200:
            raise RuntimeError("Player gateway unavailable")
        cfg = json.loads(response.read(65536))
        if ("simulated" not in cfg.get("modes",[]) or cfg.get("ticket")!=2_000_000 or
                cfg.get("rulesVersion")!="2026-12-17-online" or cfg.get("cluster") not in {None,"devnet"}):
            raise RuntimeError("Wrong game gateway")
    finally:
        conn.close()


def _settings(device):
    return tuple(device.shell("settings get global "+key) for key in
                 ("airplane_mode_on","wifi_on","mobile_data","bluetooth_on"))


@contextmanager
def outage(device, relay, *, airplane=False):
    if not airplane:
        if relay is None:
            raise ValueError("Missing rehearsal relay")
        relay.interrupt()
        try:
            yield
        finally:
            relay.restore()
        return

    # No USB route during D04. Do not turn other radios on or off independently.
    if device.virtual or relay is not None or device.mapped(None) or not device.focus():
        raise ValueError("Use a physical handset on the secure game gateway")
    before = _settings(device)
    if before[0]!="0":
        raise ValueError("Airplane mode must initially be off")
    try:
        device.shell("cmd connectivity airplane-mode enable")
        if device.shell("settings get global airplane_mode_on")!="1":
            raise RuntimeError("Android did not enable airplane mode")
        yield
    finally:
        device.shell("cmd connectivity airplane-mode disable")
        for _ in range(20):
            if _settings(device)==before:
                break
            sleep(0.5)
        else:
            raise RuntimeError("Check phone network settings after airplane mode")

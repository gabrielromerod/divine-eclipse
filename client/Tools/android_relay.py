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


@contextmanager
def outage(device, relay, *, airplane=False):
    # Only D04 requests airplane mode. A virtual rehearsal exercises the relay alone.
    original = device.shell("settings get global airplane_mode_on")
    if airplane and (device.virtual or original != "0"):
        raise ValueError("Airplane mode must initially be off")
    relay.interrupt()
    try:
        if airplane:
            device.shell("cmd connectivity airplane-mode enable")
            if device.shell("settings get global airplane_mode_on")!="1":
                raise RuntimeError("Android did not enable airplane mode")
        yield
    finally:
        relay.restore()
        if airplane:
            device.shell("cmd connectivity airplane-mode disable")
            if device.shell("settings get global airplane_mode_on")!="0":
                raise RuntimeError("Check phone network settings")

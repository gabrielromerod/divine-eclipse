"""Preview a Unity Web player on this machine, including Brotli-compressed builds."""
import argparse
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import unquote, urlsplit


class Player(SimpleHTTPRequestHandler):
    # Only files in the selected build. Never list directories or serve the project.
    def translate_path(self, url):
        root = self.server.root
        relative = unquote(urlsplit(url).path).lstrip("/") or "index.html"
        item = (root / relative).resolve()
        if root in item.parents and item.is_file():
            return str(item)
        return str(root / ".missing-player-file")

    def guess_type(self, path):
        name = path.removesuffix(".br").removesuffix(".gz")
        kind = {".wasm": "application/wasm", ".js": "application/javascript",
                ".data": "application/octet-stream", ".ttf": "font/ttf"}
        return kind.get(Path(name).suffix, super().guess_type(name))

    def end_headers(self):
        suffix = Path(urlsplit(self.path).path).suffix
        if suffix in (".br", ".gz"):
            self.send_header("Content-Encoding", "br" if suffix == ".br" else "gzip")
        self.send_header("X-Content-Type-Options", "nosniff")
        self.send_header("Cache-Control", "no-cache")
        super().end_headers()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("build", nargs="?", type=Path,
                        default=Path(__file__).resolve().parents[1] / "Divine Eclipse/Build/JourneyWeb")
    parser.add_argument("--port", type=int, default=8173)
    args = parser.parse_args()
    root = args.build.resolve()
    if not (root / "index.html").is_file() or not list((root / "Build").glob("*.loader.js")):
        parser.error("Select a Unity Web build containing index.html and Build/*.loader.js")
    with ThreadingHTTPServer(("127.0.0.1", args.port), Player) as server:
        server.root = root
        print(f"http://127.0.0.1:{server.server_port}/", flush=True)
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass

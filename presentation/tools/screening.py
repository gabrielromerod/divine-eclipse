"""Local-only preview. A Unity player directory can be mounted separately from the site."""
from http.server import SimpleHTTPRequestHandler,ThreadingHTTPServer
from functools import partial
from pathlib import Path
from urllib.parse import urlsplit
import gzip, io, sys


def accepts_gzip(header):
    weights = {}
    for part in header.lower().split(","):
        coding, _, value = part.partition(";")
        try:
            weights[coding.strip()] = float(value.partition("=")[2].strip()) if value else 1.0
        except ValueError:
            weights[coding.strip()] = 0.0
    return weights.get("gzip", weights.get("*", 0.0)) > 0


class Preview(SimpleHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def translate_path(self,path):
        p=Path(super().translate_path(path))
        if not p.resolve().is_relative_to(Path(self.directory).resolve()):return str(Path(self.directory)/'.blocked')
        return str(p)
    def list_directory(self,path):return self.send_error(404)
    def guess_type(self,path):
        p=str(path).removesuffix(".br")
        if p.endswith('.wasm'):return 'application/wasm'
        if p.endswith('.data'):return 'application/octet-stream'
        if p.endswith('.vtt'):return 'text/vtt'
        return super().guess_type(p)
    def end_headers(self):
        if urlsplit(self.path).path.endswith('.br'):self.send_header('Content-Encoding','br')
        self.send_header('X-Content-Type-Options','nosniff')
        self.send_header('Cache-Control','public, max-age=2592000' if self.path.split('?')[0].lower().endswith(('.woff2','.avif','.webp','.mp4','.png','.jpg')) else 'no-cache')
        super().end_headers()
    def send_head(self):
        self.remaining=None
        p=Path(self.translate_path(self.path))
        # Use the same text compression on the local preview and the offline copy.
        # Images and the seekable MP4 and WebM files already have compressed streams.
        document = p
        if urlsplit(self.path).path.endswith("/") and p.is_dir():
            document = Path(self.translate_path(urlsplit(self.path).path + "index.html"))
        if document.suffix in {".html", ".js", ".css", ".svg", ".vtt", ".srt"} and document.is_file():
            data = document.read_bytes()
            compressed = accepts_gzip(self.headers.get("Accept-Encoding", ""))
            self.send_response(200)
            self.send_header("Vary", "Accept-Encoding")
            self.send_header("Content-Type", self.guess_type(str(document)))
            if compressed:
                data = gzip.compress(data, compresslevel=7, mtime=0)
                self.send_header("Content-Encoding", "gzip")
            self.send_header("Content-Length", len(data))
            self.end_headers()
            return io.BytesIO(data)
        if p.suffix not in ['.mp4','.webm','.mp3','.wav'] or not p.is_file():return super().send_head()
        size=p.stat().st_size;start,end=0,size-1;part=self.headers.get('Range')
        if part:
            try:
                a,b=part.split('bytes=')[1].split('-')
                if a:start=int(a);end=min(end,int(b)) if b else end
                else:start=max(0,size-int(b))
                assert 0<=start<=end
            except Exception:return self.send_error(416)
        self.send_response(206 if part else 200)
        self.send_header('Accept-Ranges','bytes')
        if part:self.send_header('Content-Range',f'bytes {start}-{end}/{size}')
        self.send_header('Content-Type',self.guess_type(str(p)))
        self.send_header('Content-Length',end-start+1);self.end_headers()
        f=p.open('rb');f.seek(start);self.remaining=end-start+1;return f
    def copyfile(self,source,out):
        if getattr(self,'remaining',None) is None:
            try:return super().copyfile(source,out)
            except (ConnectionResetError,BrokenPipeError):return
        try:
            while self.remaining:
                block=source.read(min(1024*128,self.remaining))
                if not block:break
                out.write(block);self.remaining-=len(block)
        except (ConnectionResetError,BrokenPipeError):pass
        del self.remaining
if __name__=='__main__':
    folder=Path(sys.argv[1]).resolve();assert (folder/'index.html').is_file()
    # Several small first-paint assets can arrive at the same instant on loopback.
    ThreadingHTTPServer.request_queue_size=128
    server=ThreadingHTTPServer(('127.0.0.1',int(sys.argv[2])),partial(Preview,directory=str(folder)))
    print('Preview at http://127.0.0.1:%s/'%sys.argv[2],flush=True)
    server.serve_forever()

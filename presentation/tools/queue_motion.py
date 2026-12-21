"""Finish each cycle folio once Blender has closed the matching camera file."""
from motion_reel import *
import time
def prepare():
    todo={(g,c) for g in CAST for c in GAITS}
    played=set()
    while todo:
        for g,c in [(g,c) for g in CAST for c in GAITS if (g,c) in todo]:
            if roll(g,c):
                data=json.loads((M/'folio'/f'{g}-{c}.json').read_text())
                if data['clipped']:print('MARGIN',g,c,data['clipped'][:3],flush=True)
                todo.remove((g,c))
        for g in CAST:
            if g not in played and not any((g,c) in todo for c in GAITS):
                reel(g)
                played.add(g)
        if todo:time.sleep(14)
    finish()
if __name__=='__main__':prepare()

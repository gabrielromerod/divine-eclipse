"""Find a highlighted training control on an observed QA frame, never outside a matching lesson."""
import re
import subprocess
from time import sleep

ACTIONS = {*range(1,11),12,19,20,22,*range(25,30),*range(32,38)}


def control(frame, expected):
    if expected not in ACTIONS or not frame.startswith(b"\x89PNG"):
        return None
    width,height = [int.from_bytes(frame[i:i+4],"big") for i in (16,20)]
    if (width,height) != (1890,854):
        return None
    def decode(vf,codec):
        return subprocess.check_output(["ffmpeg","-loglevel","error","-i","-","-vf",vf,"-frames:v","1",
                                        "-vcodec",codec,"-pix_fmt","rgb24","-f","image2pipe","-"],
                                       input=frame,timeout=3)
    title = decode("crop=596:68:176:190","png")
    raw = subprocess.check_output(["tesseract","stdin","stdout","--psm","6"],input=title,
                                  stderr=subprocess.DEVNULL,timeout=5).decode(errors="ignore")
    label = re.search(r"TRAINING\s*/?\s*([0-9]{1,2})\s*OF\s*37",raw,re.I)
    if not label or int(label[1])!=expected:
        return None
    image = decode("crop=596:440:176:336","rawvideo")
    row = re.compile(rb"(?:[\xe9-\xff][\xc1-\xed][\x80-\xb4]){130,}")
    lines = []
    for y in range(440):
        for m in row.finditer(image[y*1788:(y+1)*1788]):
            lines.append((176+(m.start()+m.end())/6,y+336))
    for x,y in lines:
        match = [b for a,b in lines if 50 <= b-y <= 84 and abs(a-x)<14]
        if match and 245<=x<=704:
            return round(x),round((y+match[-1])/2)
    return None


def advance(device,capture,ids):
    for step in ids:
        # Narration gates the next exercise even after an answer is accepted.
        for n in range(4):
            if not device.focus():
                return
            frame = capture(("Lesson-" if not n else f"Check{n}-")+format(step,"02"))
            position = control(frame,step)
            if position:
                break
            sleep(1.9)
        if not position or not device.focus():
            print("Review lesson",step,flush=True)
            break
        device.shell("input tap %d %d" % position)
        print("Tapped lesson",step,flush=True)
        sleep(2.6)

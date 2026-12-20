"""Compare the original and revised runs from the matched Blender plates.

Render the close Run plates at −52 degrees for Zeus, Neith and Anubis, first
with travel_camera.py --archive and again with the revised source. Use the
18 unique poses in each cycle. Run this file with --proof for frame 07 only.
"""
import argparse
import json
import subprocess

from PIL import Image, ImageDraw

from review_motion import BLACK, EXAMPLE, FINE, GOLD, M, OUT, RULE, TONE, bar, font, ground, mark

WORK = M / 'pairs'
HEROES = tuple(EXAMPLE)
VERSIONS = (('archive', 'Original', '5aa754b4'), ('after', 'Revised', '2d46b4ad'))
FPS = 30
POSES = 18
HOLD = 6  # File 006 is frame 07 in the viewer.
CHAPTER = 6 * FPS
FULL = 3 * POSES
SLOW = 2 * POSES * 2
PHASES = ('Full speed', 'Half speed', 'Frame 07')
SIZE = (1920, 1080)
# Leave the center of the lower margin clear for a single line of captions.
CUES = {
    'Zeus': ('Zeus carries a lightning bolt.', 'On the right, the bolt swings back.', 'His free palm turns inward.'),
    'Neith': ('Neith runs with her bow.', 'The revised grip tilts the bow back.', 'Her free fingers curl inward.'),
    'Anubis': ('Anubis runs with a staff.', 'The staff tilts back at half speed.', 'His left palm faces inward.'),
}


def timing(tick):
    if tick < FULL:
        return 0, (HOLD + tick) % POSES
    if tick < FULL + SLOW:
        return 1, (HOLD + (tick - FULL) // 2) % POSES
    return 2, HOLD


def sources(hero, pose, proof):
    plates = []
    for name, _, _ in VERSIONS:
        clip = M / 'close' / hero / name / 'Run'
        path = clip / '-52deg' / f'{pose:03}.png'
        if proof and not path.with_suffix('.json').exists():
            path = clip / '-52.0deg' / path.name
        points = json.loads(path.with_suffix('.json').read_text())
        with Image.open(path) as source:
            assert source.size == (1576, 1576) and source.mode == 'RGBA', path
            plates.append((source.copy(), points))
    # The same two projected ankles independently check view, scale and stride time.
    for key in ('LeftFoot', 'RightFoot'):
        a, b = (points[key] for _, points in plates)
        assert max(abs(x-y) for x, y in zip(a, b)) < .02, (hero, pose, key, a, b)
    return plates


def layout(hero, phase):
    page = Image.new('RGB', SIZE, BLACK)
    mark(page, (44, 63), hero, 72, TONE, 500, True)
    rule = round(font(72, 500, True).getlength(hero)) + 76
    bar(page, rule, 39, rule, 89)
    mark(page, (rule+33, 65), 'RUN', 29, GOLD, 600, spacing=5)
    for i, label in enumerate(PHASES):
        x = 1240 + i*214
        color = GOLD if phase == i else FINE
        mark(page, (x+(114 if i == 2 else 100), 62), label, 30, color, 600 if phase == i else 400, anchor='mm')
        if i == 2:
            for dx in (29, 39):
                ImageDraw.Draw(page).rectangle((x+dx, 52, x+dx+4, 72), fill=color)
        ImageDraw.Draw(page).rectangle((x+18, 99, x+182, 101), fill=GOLD if phase == i else RULE)
    bar(page, 46, 127, 1874, 127)
    bar(page, 960, 156, 960, 953)
    for col, (_, label, code) in enumerate(VERSIONS):
        x = 46 + 938*col
        mark(page, (x, 172), label.upper(), 31, GOLD if col else FINE, 700, spacing=4)
        mark(page, (x+188, 172), code, 24, FINE, 400)
        mark(page, (x+524, 172), 'Free hand', 30, TONE, 500)
        mark(page, (x+524, 580), EXAMPLE[hero]+' grip', 30, TONE, 500)
    bar(page, 46, 984, 1874, 984)
    mark(page, (46, 1033), 'Divine Eclipse', 26, GOLD, 600, True, spacing=2)
    mark(page, (1874, 1033), f'{HEROES.index(hero)+1:02}   /   03', 26, FINE, 500, anchor='rm', spacing=2)
    return page


def viewport(source, center, size, ratio, glow=1):
    # Use fractional centers so close-ups follow the wrist without pixel snapping.
    # The same ratio on both axes preserves the proportions of each pose.
    x, y = center
    w, h = size
    a, b = w*ratio/2, h*ratio/2
    box = (x-a, y-b, x+a, y+b)
    assert 0 <= x-a and x+a <= source.width and 0 <= y-b and y+b <= source.height
    cut = source.resize(size, Image.Resampling.LANCZOS, box=box)
    matte = ground(w, h, glow).copy()
    matte.paste(cut, (0, 0), cut)
    return matte


def panels(hero, pose, proof=False):
    # Fixed source camera and crop for every body. Only the hand insets track the rig.
    result = []
    for image, points in sources(hero, pose, proof):
        l, t, r, b = image.getbbox()
        assert l >= 345 and r <= 1355 and t >= 27 and b <= 1549, (hero, pose, image.getbbox())
        result.append(viewport(image, (850, 788), (500, 744), 2.1))
        for joint, dx, dy in (('GripL', -22, -6), ('GripR', -13, -3)):
            x, y = points[joint]
            result.append(viewport(image, (x+dx, y+dy), (366, 336), 2/3, 1.55))
    return result


def assemble(background, photos):
    frame = background.copy()
    for col, x in enumerate((46, 984)):
        body, free, grip = photos[3*col:3*col+3]
        frame.paste(body, (x, 209))
        frame.paste(free, (x+524, 209))
        frame.paste(grip, (x+524, 617))
    return frame


def timestamp(frame):
    seconds, remainder = divmod(frame, FPS)
    return f'00:00:{seconds:02}.{round(1000*remainder/FPS):03}'


def tracks():
    metadata = [';FFMETADATA1', 'title=Divine Eclipse | Original and revised runs']
    lines = ['WEBVTT', '']
    boundaries = (0, FULL, FULL + SLOW, CHAPTER)
    for num, hero in enumerate(HEROES):
        start = num*CHAPTER
        metadata.extend(('[CHAPTER]', f'TIMEBASE=1/{FPS}', f'START={start}',
                         f'END={start+CHAPTER}', f'title={hero}'))
        lines.extend((f'NOTE index.html#{hero}/Run/07', ''))
        for lo, hi, cue in zip(boundaries, boundaries[1:], CUES[hero]):
            lines.extend((f'{timestamp(start+lo)} --> {timestamp(start+hi)}', cue, ''))
    meta = WORK / 'chapters.txt'
    vtt = WORK / 'before-after.vtt'
    meta.write_text('\n'.join(metadata)+'\n', encoding='utf-8')
    vtt.write_text('\n'.join(lines).rstrip()+'\n', encoding='utf-8')
    return meta, vtt


def check(movie):
    info = json.loads(subprocess.check_output([
        'ffprobe', '-v', 'error', '-of', 'json', '-show_chapters', '-show_streams', str(movie)]))
    chapters = info['chapters']
    assert tuple(ch['tags']['title'] for ch in chapters) == HEROES
    for n, ch in enumerate(chapters):
        assert float(ch['start_time']) == n*CHAPTER/FPS
        assert float(ch['end_time']) == (n+1)*CHAPTER/FPS
    video, = (s for s in info['streams'] if s['codec_type'] == 'video')
    assert (video['width'], video['height']) == SIZE
    assert video['avg_frame_rate'] == f'{FPS}/1'
    assert int(video['nb_frames']) == CHAPTER*len(HEROES)
    subs, = (s for s in info['streams'] if s['codec_type'] == 'subtitle')
    assert subs['tags']['language'] == 'eng'
    subprocess.run(['ffmpeg', '-v', 'error', '-xerror', '-threads', '3', '-i', str(movie),
                    '-map', '0:v:0', '-f', 'null', '-'], check=True)


def encode():
    movie = WORK / 'before-after.mp4'
    meta, captions = tracks()
    # Each section starts at frame 07. Full and half speed both finish on 06.
    # Hold the next pose without blending, warping or inventing intermediate frames.
    keys = ','.join(str((n*CHAPTER+t)/FPS) for n in range(len(HEROES)) for t in (0, FULL, FULL+SLOW))
    cmd = [
        'ffmpeg', '-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'rgb24',
        '-s', '1920x1080', '-r', str(FPS), '-i', '-', '-f', 'ffmetadata', '-i', str(meta),
        '-f', 'webvtt', '-i', str(captions), '-map', '0:v:0', '-map', '2:s:0',
        '-map_metadata', '1', '-map_chapters', '1', '-an', '-c:v', 'libx264', '-threads', '3',
        '-crf', '15', '-preset', 'medium', '-g', '54', '-force_key_frames', keys,
        '-vf', 'scale=out_color_matrix=bt709:out_range=tv,format=yuv420p',
        '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'bt709',
        '-c:s', 'mov_text', '-metadata:s:s:0', 'language=eng', '-disposition:s:0', '0',
        '-movflags', '+faststart', str(movie)]
    with subprocess.Popen(cmd, stdin=subprocess.PIPE) as process:
        with process.stdin as stream:
            for hero in HEROES:
                print('Composing', hero, flush=True)
                plates = [panels(hero, p) for p in range(POSES)]
                pages = [layout(hero, phase) for phase in range(3)]
                for tick in range(CHAPTER):
                    phase, pose = timing(tick)
                    stream.write(assemble(pages[phase], plates[pose]).tobytes())
        if process.wait():
            raise RuntimeError('FFmpeg failed to encode the comparison')
    check(movie)
    for file in (movie, captions):
        file.replace(OUT / file.name)
    print('Verified', len(HEROES)*CHAPTER, 'frames and', len(HEROES), 'chapters')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--proof', action='store_true', help='Save frame 07 proofs in the scratch directory.')
    args = parser.parse_args()
    WORK.mkdir(parents=True, exist_ok=True)
    if args.proof:
        for hero in HEROES:
            assemble(layout(hero, 2), panels(hero, HOLD, True)).save(WORK / f'{hero}-07.png')
    else:
        encode()


if __name__ == '__main__':
    main()

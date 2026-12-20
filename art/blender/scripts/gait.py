"""In-place human locomotion. -Y is travel, Z up. Angles below are in degrees."""
from math import pi, cos, sin, sqrt, radians, degrees, acos
from mathutils import Vector as V, Matrix
from catalog import ROSTER

# Keep the ten-take Unity model contract. Walk is a separate action and sidecar take.
WALK_FRAMES = 32
WALK_PACE = 1.425  # m/s for the authored walk, never a gameplay speed
GAITS = ('Run', 'Walk')
PAIRED = {'Raijin', 'Viracocha', 'Supay', 'Athena'}
POLES = {'Anubis', 'Poseidon', 'Viracocha', 'Pachamama'}


def holds(god, side):
    return side < 0 or god in PAIRED


def walk_step(phase):
    """Half a cycle with a planted sole, followed by a low toe clearance arc."""
    length = WALK_PACE * WALK_FRAMES / 30
    if phase <= .5:
        return (phase - .25) * length, 0., 0.
    u = 2 * phase - 1
    curve = u * u * (3 - 2 * u)
    rise = sin(pi * u) ** 2
    pitch = rise * (29 - 47 * u)
    return length * (phase - .25 - curve), rise * (.147 - .088 * u), pitch


def beat(t, run):
    # Run's left ankle crosses beneath the pelvis two frames after contact.
    # Walk reaches this same point one quarter of a cycle after initial contact.
    return 2 * pi * t + (pi / 2 - 2 * pi * 2 / 18 if run else 0)


def stride(god, t, run):
    a = t * 2 * pi
    b = beat(t, run)
    role = ROSTER[god][1]
    if run:
        pace = {'Tank': .89, 'Assassin': 1.058}.get(role, 1.)
        sway = .031 * cos(a - .61)
        bounce = -.114 + .035 * cos(2 * a + 1.89) - .016 * (pace - 1) * 13
        lean = 11.4 * pace + 1.64 * sin(2 * a - .74)
        tilt = 2.9 * cos(a - .24)
        yaw = 12.3 * cos(b + .07)
    else:
        sway = .034 * sin(a)
        bounce = -.077 - .034 * cos(2 * a)
        lean = 3.4 + .94 * sin(2 * a - .45)
        tilt = 2.25 * sin(a)
        yaw = 7.4 * cos(b + .11)
    return V((sway, 0, bounce)), lean, tilt, yaw


def tangent(s, angle, spread):
    a, r = radians(angle), radians(spread)
    return V((s * sin(r), -sin(a) * cos(r), -cos(a) * cos(r)))


def pronated(s, direction, roll):
    # The sculpt's -Y is the palm, +Z the thumb. Build a stable anatomical
    # frame rather than inheriting the T-pose or twisting just the socket.
    x = direction * s
    a = radians(roll)
    back = V((s * cos(a), 0., sin(a)))
    y = (back - x * x.dot(back)).normalized()
    return Matrix((x, y, x.cross(y))).transposed().to_quaternion().normalized()


def hinge(spread, flare, bend):
    # Solve the sagittal angle for a 3D elbow bend despite outboard armour clearance.
    a, b = radians(spread), radians(flare)
    k = (cos(radians(bend)) - sin(a) * sin(b)) / (cos(a) * cos(b))
    return degrees(acos(max(-1., min(1., k))))


def pole_height(q, god):
    # The ferrule has a nine-sided cross section. Use the actual lowest vertex.
    r = (.024 if god == 'Pachamama' else .026) * .85
    return max(-(q @ V((r * sin(2*pi*j/9), -r * cos(2*pi*j/9), -1.15))).z for j in range(9))


def arms(god, name, t, offset, D):
    from motion import SIDES, X, Z, rot, BONES
    from gestures import origin
    run = name == 'Run'
    heavy = ROSTER[god][1] == 'Tank'
    for s, side in SIDES:
        upper, lower, wrist = (side + k for k in ('UpperArm','LowerArm','Hand'))
        socket = 'Sign' if s < 0 else 'LeftSign'
        loaded = holds(god, s)
        pole = loaded and god in POLES
        phase = beat(t, run) + (0 if s > 0 else pi)
        drive = cos(phase - .09)
        lag = sin(phase - .24)
        # Keep a gap beside the breastplate. The elbow, then the wrist,
        # trail the shoulder. The rear arm travels further than the front.
        spread = 19 if heavy else 18
        if god in ('Pachamama', 'Supay', 'Raijin', 'Athena'): spread += 4
        if pole: spread = 18 if god != 'Viracocha' else 19
        if loaded and god == 'Neith': spread = 24
        if god == 'Zeus' and loaded: spread = 23
        if god == 'Ares':
            # The flared left thigh plate catches the free knuckles midway
            # through a stop. Lift the elbow out on the trailing beat.
            spread = 23 if loaded else 24 + 3 * (.5 + .5 * drive)
        if god == 'Neith' and not loaded: spread = 20
        if god == 'Athena' and s > 0: spread = 25
        spread += (1.7 if run else .9) * lag
        if run:
            arm = (-10 - 21 * drive) if loaded else (-14 - 36 * drive)
            bend = 85.3 - 3.3 * cos(phase - .43)
            if pole: arm, bend = -10 - 7 * drive, 84.6 + 2.9 * drive
        else:
            arm = (-3 - 14 * drive) if loaded else (-3 - 18 * drive)
            bend = (53 - 5 * lag) if loaded else (37 - 3.4 * cos(phase + .28))
            if pole: arm, bend = 10 - 8 * drive, 58 + 4 * drive - 1.5 * lag
        flare = (6 if loaded else 6.5) + .8 * lag
        if god == "Athena" and s > 0: flare = 11
        if god == 'Ares' and not loaded:
            # Leave room for the raised thigh as the two strides cross.
            flare += 3.6 * (.5 + .5 * drive)
        pitch = arm + hinge(spread, flare, bend)
        roll = (9.0 if run else 7.5) + 1.0 * sin(phase - .67)
        if pole: roll = 5.5 + .4 * lag
        swing = tangent(s, arm, spread)
        fore = tangent(s, pitch, flare)
        D[upper] = (s * X).rotation_difference(swing)
        D[lower] = pronated(s, fore, roll)
        # A small, delayed wrist extension gives the prop inertia. Fingers
        # and item share a pivot and axis throughout the entire stride.
        follow = (-3.6 if run else -2.8) * lag
        if pole: follow = (.8 - 1.4 * lag) if run else (3.7 - 1.6 * lag)
        grip = pronated(s, tangent(s, pitch + follow, flare), roll)
        twist = {'Neith':-25, 'Horus':-16, 'Ares':-10, 'Susanoo':-18,
                 'Raijin':-7*s, 'Athena':55 if s > 0 else 0}.get(god, 0)
        item = Z.rotation_difference(grip @ Z) @ rot(0, 0, twist)
        D[wrist] = D['Grip' + side[0]] = grip
        D[socket] = item if loaded else grip
        if pole:
            # Meet the ground with the clavicle, without changing wrist,
            # elbow bend, palm roll or the distance between fingers and shaft.
            base = origin(side + 'Shoulder', offset, D)
            reach = .353 * swing.z + .301 * fore.z + (grip @ V((s*.089, -.049, 0))).z
            rise = pole_height(item, god) - base.z - reach
            key = side + 'Shoulder'
            clavicle = D[key] @ (BONES[upper][0] - BONES[key][0])
            level = V((clavicle.x, clavicle.y, 0)).normalized()
            target = level * sqrt(max(0, .25**2 - rise**2)) + Z * rise
            D[key] = clavicle.rotation_difference(target) @ D[key]

def cyclic_handles(action):
    """Give the seam the same slope from either side, including quaternion channels."""
    for layer in action.layers:
        for strip in layer.strips:
            for bag in strip.channelbags:
                for curve in bag.fcurves:
                    p = curve.keyframe_points
                    if len(p) < 4: continue
                    # Central differences across the repeated knot. Retain a
                    # true rest tangent where the sign of velocity reverses.
                    lead = p[1].co.y - p[0].co.y
                    trail = p[-1].co.y - p[-2].co.y
                    tangent = (lead + trail) / 2 if lead * trail > 0 else 0.
                    for key in (p[0], p[-1]):
                        key.interpolation = 'BEZIER'
                        key.handle_left_type = key.handle_right_type = 'FREE'
                        x, y = key.co
                        dx = (p[1].co.x - p[0].co.x) / 3
                        key.handle_left = x - dx, y - tangent/3
                        key.handle_right = x + dx, y + tangent/3
                    curve.update()

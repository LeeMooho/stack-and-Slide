import re
import numpy as np
from pathlib import Path

scene = Path("Assets/Scenes/stage1_1.unity").read_text()
objs = {
    k: v
    for k, v in re.findall(r"^--- !u!\d+ &(\d+)(.*?)(?=^--- |\Z)", scene, re.M | re.S)
}


def points(face):
    ids = re.findall(
        r"fileID: (\d+)", re.search("  " + face + ":\n((?:  - .*\n)+)", scene)[1]
    )
    for i in ids:
        p = objs[re.search(r"m_PrefabInstance: {fileID: (\d+)", objs[i])[1]]
        yield (
            re.search("m_TransformParent: {fileID: (.*?)}", p)[1],
            tuple(
                float(re.search(r"m_LocalPosition." + a + r"\s+value: (.*)", p)[1])
                for a in "xyz"
            ),
        )


def vec(s):
    return np.array([float(x) for x in re.findall(r"[xyzw]: ([-.\de+]+)", s)])


def world(parent, p):
    if parent == "0":
        return p.round(4)
    obj = objs[parent]

    def get(key):
        return vec(re.search("m_Local" + key + ": .*", obj)[0])

    q = get("Rotation")
    v = p * get("Scale")
    v += 2 * np.cross(q[:3], np.cross(q[:3], v) + q[3] * v)
    return world(re.search("m_Father: {fileID: (.*?)}", obj)[1], v + get("Position"))


faces = [[world(t, p) for t, p in points(f)] for f in ["floor", "wall", "frontwall"]]
assert all(len(face) == 64 for face in faces)
floor_prefab = Path("Assets/Prefabs/Cube (0.0).prefab").read_text()
assert "m_Size: {x: 1, y: 1, z: 1}" in floor_prefab
assert all(center[1] == 0 for center in faces[0])


def cells(name):
    raw = Path(f"Assets/Prefabs/{name}Block.prefab").read_text()
    offset = next(
        v for v in map(vec, re.findall("m_LocalPosition: .*", raw)) if v.any()
    )
    result = []
    for c in raw.split("BoxCollider:")[1:]:
        if re.search("m_Enabled: (.)", c)[1] == "0":
            continue
        assert "m_IsTrigger: 1" in c
        assert np.allclose(vec(re.search("m_Size: .*", c)[0]), 0.95)
        result.append(offset + vec(re.search("m_Center: .*", c)[0]))
    assert len(result) == 4
    return np.array(result)


def verify_drop(shape, pose, supports=()):
    # Check each half-step of the vertical path after translating above the board.
    assert np.allclose(
        (np.array(pose) - [5, 9, 5]) * 2, np.round((np.array(pose) - [5, 9, 5]) * 2)
    )
    for height in np.arange(9, pose[1] - 0.01, -0.5):
        moving = shape + [pose[0], height, pose[2]]
        assert min(moving[:, 1]) >= 1
        for support in supports:
            assert all(np.max(abs(cell - support)) >= 0.95 for cell in moving)
    assert min((shape + pose)[:, 1]) == 1


def mask(blocks):
    result = []
    for axis, face in zip([1, 2, 0], faces):
        hits = []
        for i, origin in enumerate(face):
            delta = blocks - origin
            if any(
                0 < d[axis] <= 10 and max(abs(np.delete(d, axis))) < 0.475
                for d in delta
            ):
                hits.append(i)
        result.append(hits)
    return result


data = Path("Assets/Gameplay/Data/Challenge.cs").read_text()
for id, name, pose in [(102, "I", [3.5, 1, 3]), (103, "O", [3.5, 1, 3.5])]:
    shape = cells(name)
    if id == 103:
        shape = shape[:, [0, 2, 1]]  # X rotation +90, original z is zero
    target = data.split(f"id == {id})")[1].split(";")[0]
    verify_drop(shape, pose)
    expected = [
        list(map(int, s.split(","))) for s in re.findall(r"Face\((.*?)\)", target)
    ]
    assert mask(shape + pose) == expected

legacy = (
    Path("Assets/script/StageManager.cs")
    .read_text()
    .split("void stage101()")[1]
    .split("void stage102()")[0]
)
expected = [
    [i for i, x in enumerate(re.findall("[01]", a)) if x == "1"]
    for a in re.findall(r"new int\[64\]\{(.*?)\}", legacy, re.S)
]
a = cells("A1")
verify_drop(a, [3.5, 1.5, 3.5])
verify_drop(a * [1, -1, -1], [3.5, 1.5, 3.5], a + [3.5, 1.5, 3.5])
tower = np.vstack([a, a * [1, -1, -1]]) + [3.5, 1.5, 3.5]
assert len(set(map(tuple, tower))) == 8
assert mask(tower) == expected
print("101-103 YAML projections passed")

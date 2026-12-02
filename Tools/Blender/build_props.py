"""Author compact, editable 3D props for Back to Atoms in Blender 5.2+."""
import bpy
import bmesh
import math
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Tools" / "Blender" / "back_to_atoms_props.blend"

bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
for mesh in list(bpy.data.meshes):
    if mesh.users == 0:
        bpy.data.meshes.remove(mesh)

bpy.context.scene.unit_settings.system = "METRIC"
bpy.context.scene.unit_settings.scale_length = 1.0


def material(name, rgba, roughness=0.55):
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = rgba
    mat.use_nodes = True
    bsdf = next(node for node in mat.node_tree.nodes if node.type == "BSDF_PRINCIPLED")
    bsdf.inputs["Base Color"].default_value = rgba
    bsdf.inputs["Roughness"].default_value = roughness
    return mat


YELLOW = material("M_BananaGold", (0.82, 0.58, 0.13, 1))
BROWN = material("M_BananaTip", (0.25, 0.16, 0.08, 1))
LEMON = material("M_LemonGold", (0.93, 0.71, 0.12, 1))
LEMON_TIP = material("M_LemonTip", (0.36, 0.43, 0.17, 1))


def mesh_object(name, vertices, faces, materials, face_material, uvs):
    ground = min(vertex[2] for vertex in vertices)
    vertices = [(x, y, z - ground) for x, y, z in vertices]
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(vertices, [], [tuple(reversed(face)) for face in faces])
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    for mat in materials:
        mesh.materials.append(mat)
    uv_map = mesh.uv_layers.new(name="UVMap")
    for polygon, mat_index, face_uv in zip(mesh.polygons, face_material, uvs):
        polygon.material_index = mat_index
        polygon.use_smooth = True
        for loop_index, uv in zip(polygon.loop_indices, reversed(face_uv)):
            uv_map.data[loop_index].uv = uv
    editable = bmesh.new()
    editable.from_mesh(mesh)
    bmesh.ops.triangulate(editable, faces=[face for face in editable.faces if len(face.verts) > 4])
    editable.to_mesh(mesh)
    editable.free()
    mesh.update()
    return obj


def banana():
    verts, faces, mats, uvs = [], [], [], []
    rings, sides = 5, 5
    for i in range(rings):
        t = i / (rings - 1)
        x = -0.84 + 1.68 * t
        y = 0.22 + 0.18 * math.sin(math.pi * t)
        z = 0.08 * math.sin(math.pi * t)
        radius = 0.035 + 0.18 * math.sin(math.pi * t) ** 0.72
        for j in range(sides):
            a = 2 * math.pi * j / sides
            # Five gentle ridges make the skin read as fruit, not a bent cylinder.
            ridge = 1 + 0.055 * math.cos(5 * a)
            verts.append((x, z + radius * math.sin(a) * ridge,
                          y + radius * math.cos(a) * ridge))
    for i in range(rings - 1):
        for j in range(sides):
            k = (j + 1) % sides
            faces.append((i * sides + j, i * sides + k,
                          (i + 1) * sides + k, (i + 1) * sides + j))
            mats.append(0)
            uvs.append(((0.72 * i / (rings - 1), j / sides),
                        (0.72 * i / (rings - 1), (j + 1) / sides),
                        (0.72 * (i + 1) / (rings - 1), (j + 1) / sides),
                        (0.72 * (i + 1) / (rings - 1), j / sides)))
    faces.append(tuple(reversed(range(sides))))
    faces.append(tuple((rings - 1) * sides + j for j in range(sides)))
    mats.extend((1, 1))
    for center_v in (0.25, 0.75):
        uvs.append(tuple((0.86 + .11 * math.cos(2 * math.pi * j / sides),
                          center_v + .11 * math.sin(2 * math.pi * j / sides)) for j in range(sides)))
    return mesh_object("SM_Banana", verts, faces, (YELLOW, BROWN), mats, uvs)


def lemon():
    verts, faces, mats, uvs = [], [], [], []
    rings, sides = 5, 5
    for i in range(rings):
        t = i / (rings - 1)
        x = -0.58 + 1.16 * t
        radius = 0.34 * math.sin(math.pi * t) ** 0.8 + 0.025
        for j in range(sides):
            a = 2 * math.pi * j / sides
            verts.append((x, radius * math.sin(a), 0.39 + radius * math.cos(a)))
    for i in range(rings - 1):
        for j in range(sides):
            k = (j + 1) % sides
            faces.append((i * sides + j, i * sides + k,
                          (i + 1) * sides + k, (i + 1) * sides + j))
            mats.append(0)
            uvs.append(((0.72 * i / (rings - 1), j / sides),
                        (0.72 * i / (rings - 1), (j + 1) / sides),
                        (0.72 * (i + 1) / (rings - 1), (j + 1) / sides),
                        (0.72 * (i + 1) / (rings - 1), j / sides)))
    faces.append(tuple(reversed(range(sides))))
    faces.append(tuple((rings - 1) * sides + j for j in range(sides)))
    mats.extend((1, 1))
    for center_v in (0.25, 0.75):
        uvs.append(tuple((0.86 + .11 * math.cos(2 * math.pi * j / sides),
                          center_v + .11 * math.sin(2 * math.pi * j / sides)) for j in range(sides)))
    return mesh_object("SM_Lemon", verts, faces, (LEMON, LEMON_TIP), mats, uvs)


created = (banana(), lemon())
for obj in created:
    obj.location = (0, 0, 0)
    obj.rotation_euler = (0, 0, 0)
    obj.scale = (1, 1, 1)

bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE))
print("ASSET_SOURCE", SOURCE)
for obj in created:
    triangles = sum(len(poly.vertices) - 2 for poly in obj.data.polygons)
    print("ASSET", obj.name, "tris", triangles, "dimensions", tuple(round(v, 3) for v in obj.dimensions))

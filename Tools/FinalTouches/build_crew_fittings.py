"""Original fitted steel helmet and timber two-berth alcove. Blender 4.5, metres."""
import bpy, math, json
from mathutils import Vector
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Assets/WatchDemo/Resources/FinalTouches'
REPORT={}
def v(p): return Vector((p[0],-p[2],p[1]))
def reset():
    bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def material(name,col):
    m=bpy.data.materials.new(name);m.diffuse_color=(*col,1);return m
def box(name,p,s,m,bevel=.008):
    bpy.ops.mesh.primitive_cube_add(size=1,location=v(p));o=bpy.context.object;o.name=name;o.scale=(s[0],s[2],s[1])
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(m)
    if bevel:
        mod=o.modifiers.new('Soft working edges','BEVEL');mod.width=bevel;mod.segments=2;bpy.ops.object.modifier_apply(modifier=mod.name)
    return o
def cylinder(name,a,b,r,m,sides=16):
    a,b=v(a),v(b);d=b-a
    bpy.ops.mesh.primitive_cylinder_add(vertices=sides,radius=r,depth=d.length,location=(a+b)/2)
    o=bpy.context.object;o.name=name;o.rotation_euler=d.to_track_quat('Z','Y').to_euler();o.data.materials.append(m)
    for f in o.data.polygons:f.use_smooth=len(f.vertices)==4
    return o
def rings(name,levels,m,sides=32):
    pts=[v((math.sin(a*math.tau/sides)*x,y,math.cos(a*math.tau/sides)*z)) for y,x,z in levels for a in range(sides)]
    faces=[]
    for j in range(len(levels)-1):
        for i in range(sides):faces.append((j*sides+i,j*sides+(i+1)%sides,(j+1)*sides+(i+1)%sides,(j+1)*sides+i))
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(pts,[],faces);mesh.update()
    o=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(o);o.data.materials.append(m)
    for f in mesh.polygons:f.use_smooth=True
    return o
def export(name):
    # One renderer per material, except independently inspected/contacted pieces.
    groups={}
    for o in list(bpy.context.scene.objects):
        if o.type=='MESH' and o.name not in ['HelmetLens','LowerMattress','UpperMattress']:
            groups.setdefault(o.data.materials[0].name,[]).append(o)
    for key,objects in groups.items():
        bpy.ops.object.select_all(action='DESELECT')
        for o in objects:o.select_set(True)
        bpy.context.view_layer.objects.active=objects[0];bpy.ops.object.join();bpy.context.object.name='Fitting_'+key
    meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
    for o in meshes:
        bpy.ops.object.select_all(action='DESELECT');o.select_set(True);bpy.context.view_layer.objects.active=o
        bpy.ops.object.transform_apply(location=False,rotation=True,scale=True)
        bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(island_margin=.02);bpy.ops.object.mode_set(mode='OBJECT')
    bpy.ops.wm.save_as_mainfile(filepath=str(Path(__file__).with_name(name+'.blend')))
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.export_scene.fbx(filepath=str(OUT/(name+'.fbx')),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
    REPORT[name]={'triangles':sum(sum(len(f.vertices)-2 for f in o.data.polygons) for o in meshes),'mesh_parts':len(meshes)}
reset()
ochre=material('Enamel',(.58,.37,.11));dark=material('Iron',(.06,.065,.055));brass=material('Brass',(.45,.30,.13));glass=material('Lens',(.12,.15,.15))
# Coordinates relative to the eye reference. Clears the previous fitted cap by 6 mm.
rings('Rolled hardhat brim',[(.067,.118,.126),(.075,.124,.132),(.085,.122,.130),(.093,.111,.118)],ochre)
rings('Pressed steel hardhat',[(.084,.111,.117),(.120,.113,.118),(.154,.104,.110),(.188,.081,.086),(.211,.049,.054),(.218,.003,.003)],ochre)
rings('Dark helmet liner',[(.067,.110,.118),(.076,.111,.119)],dark)
for i in range(10):
    a=-1.15+i*.23
    cylinder('Pressed crown ridge',(0,.100+math.cos(a)*.122,math.sin(a)*.107),(0,.100+math.cos(a+.23)*.122,math.sin(a+.23)*.107),.006,ochre,10)
box('Lamp steel bracket',(0,.124,.127),(.074,.063,.014),brass,.004)
cylinder('Lamp housing',(0,.124,.131),(0,.124,.160),.040,dark,24)
cylinder('Lamp brass bezel',(0,.124,.158),(0,.124,.169),.034,brass,24)
cylinder('HelmetLens',(0,.124,.168),(0,.124,.174),.027,glass,24)
for side in [-1,1]:cylinder('Side strap rivet',(side*.111,.104,0),(side*.115,.104,0),.007,brass,10)
export('KeeperHardhat')
reset()
wood=material('Wood',(.25,.14,.07));iron=material('Iron',(.055,.065,.06));brass=material('Brass',(.45,.30,.13));cloth=material('Blanket',(.18,.26,.26));linen=material('Linen',(.65,.60,.46))
# A two-berth timber frame with foot-end wardrobe and an overhead cupboard.
for x in [-.51,.51]:
    for z in [-1.04,1.04]:box('Oak corner post',(x,1.18,z),(.075,2.36,.075),wood)
for i,y in enumerate([.44,1.63]):
    for x in [-.49,.49]:box('Berth side rail '+str(i),(x,y,0),(.075,.16,2.12),wood)
    for z in [-1.02,1.02]:box('Berth end rail '+str(i),(0,y,z),(1.02,.16,.075),wood)
    box('Slatted berth base '+str(i),(0,y+.035,0),(.94,.055,1.99),wood,.002)
    box('LowerMattress' if i==0 else 'UpperMattress',(0,y+.14,0),(.91,.19,1.96),linen,.045)
    box('Folded wool blanket '+str(i),(0,y+.238,-.22),(.925,.028,1.50),cloth,.010)
    for z in [-.87,-.82]:box('Blanket woven stripe '+str(i),(0,y+.254,z),(.88,.008,.018),linen,.002)
    box('Pillow '+str(i),(0,y+.29,.73),(.65,.13,.37),linen,.06)
    box('Fitted head panel '+str(i),(0,y+.34,1.035),(.96,.58,.045),wood)
    if i==1:
        for x in [-.51,.51]:box('Upper safety rail',(x,2.12,-.14),(.045,.075,1.72),wood)
for z in [.47,.91]:cylinder('Ladder upright',(-.59,.10,z),(-.59,2.17,z),.022,wood)
for i in range(6):cylinder('Ladder rung',(-.60,.28+i*.29,.47),(-.60,.28+i*.29,.91),.018,brass)
box('Wardrobe carcass',(0,1.20,-1.31),(1.04,2.40,.44),wood)
# Door faces point into the room (-X), with actual inset panels and two handles.
for z in [-1.43,-1.20]:
    box('Wardrobe inset door',(-.536,1.28,z),(.025,2.06,.204),wood,.004)
    box('Wardrobe recessed panel',(-.552,1.30,z),(.009,1.78,.153),iron,.003)
    cylinder('Wardrobe brass handle',(-.58,1.17,z+.06),(-.58,1.31,z+.06),.009,brass,12)
box('Overhead fitted cupboard',(0,2.51,.18),(1.04,.25,1.80),wood)
for z in [-.30,.60]:box('Cupboard brass pull',(-.54,2.51,z),(.035,.025,.15),brass,.004)
export('KeeperBunks')
Path(__file__).with_name('crew-fittings-report.json').write_text(json.dumps(REPORT,indent=2)+'\n')
print(REPORT)

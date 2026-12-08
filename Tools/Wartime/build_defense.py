"""Original low-poly gallery gun and contact mines; metres, Blender 4.5."""
import bpy,math,json
from mathutils import Vector
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Assets/WatchDemo/Resources/Wartime';OUT.mkdir(parents=True,exist_ok=True)
def v(p):return Vector((p[0],-p[2],p[1]))
def material(name,color):
 m=bpy.data.materials.new(name);m.diffuse_color=(*color,1);return m
steel=material('GunSteel',(.17,.23,.22));edge=material('GunEdge',(.36,.39,.35));rubber=material('GunRubber',(.025,.03,.025));brass=material('GunBrass',(.55,.35,.10));rust=material('MineRust',(.27,.14,.075))
def box(n,p,s,m,b=.01):
 bpy.ops.mesh.primitive_cube_add(size=1,location=v(p));o=bpy.context.object;o.name=n;o.scale=(s[0],s[2],s[1]);bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(m)
 if b:q=o.modifiers.new('Rounded casting','BEVEL');q.width=b;q.segments=2;bpy.ops.object.modifier_apply(modifier=q.name)
 return o
def cyl(n,a,b,r,m,sides=16):
 a,b=v(a),v(b);d=b-a;bpy.ops.mesh.primitive_cylinder_add(vertices=sides,radius=r,depth=d.length,location=(a+b)/2);o=bpy.context.object;o.name=n;o.rotation_euler=d.to_track_quat('Z','Y').to_euler();o.data.materials.append(m)
 for f in o.data.polygons:f.use_smooth=len(f.vertices)==4
 return o
def torus(n,p,r,t,m,rotation=(math.pi/2,0,0)):
 bpy.ops.mesh.primitive_torus_add(major_segments=24,minor_segments=6,major_radius=r,minor_radius=t,location=v(p),rotation=rotation);o=bpy.context.object;o.name=n;o.data.materials.append(m)
def clear():bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
report={}
def export(name):
 objects=[o for o in bpy.context.scene.objects if o.type=='MESH'];report[name]={'triangles':sum(sum(len(f.vertices)-2 for f in o.data.polygons) for o in objects)}
 # One renderer with material submeshes; authoring objects remain in the saved blend.
 bpy.ops.wm.save_as_mainfile(filepath=str(Path(__file__).with_name(name+'.blend')))
 bpy.ops.object.select_all(action='SELECT');bpy.context.view_layer.objects.active=objects[0];bpy.ops.object.join();o=bpy.context.object;o.name=name
 bpy.ops.object.transform_apply(location=True,rotation=True,scale=True);bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(island_margin=.02);bpy.ops.object.mode_set(mode='OBJECT')
 bpy.ops.export_scene.fbx(filepath=str(OUT/(name+'.fbx')),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
clear()
cyl('Bolted deck flange',(0,0,0),(0,.08,0),.27,steel,24);cyl('Cast tapered pedestal',(0,.08,0),(0,1.10,0),.105,steel);cyl('Traverse bearing',(0,1.02,0),(0,1.12,0),.18,edge,24)
for i in range(8):
 a=i*math.tau/8;cyl('Deck bolt',(.21*math.cos(a),.075,.21*math.sin(a)),(.21*math.cos(a),.10,.21*math.sin(a)),.018,brass,6)
for x in [-.18,.18]:box('Elevation yoke',(x,1.14,0),(.065,.22,.19),steel);cyl('Elevation pin',(x-.04,1.22,0),(x+.04,1.22,0),.06,brass)
export('DeckGunBase');clear()
box('Receiver',(0,.025,.15),(.20,.19,.57),steel);cyl('Barrel',(0,.055,.38),(0,.055,1.38),.035,edge,20);cyl('Cooling shroud',(0,.055,.38),(0,.055,.72),.055,steel,20)
for z in [.42,.49,.56,.63,.70]:cyl('Cooling ring',(0,.055,z),(0,.055,z+.018),.062,edge)
cyl('Muzzle brake',(0,.055,1.36),(0,.055,1.51),.048,steel);cyl('Black bore',(0,.055,1.51),(0,.055,1.512),.027,rubber)
cyl('Drum magazine',(-.095,.255,.06),(.095,.255,.06),.205,steel,32)
for x in [-.098,.098]:cyl('Drum rim',(x-.008,.255,.06),(x+.008,.255,.06),.21,edge,32);cyl('Drum hub',(x-.012,.255,.06),(x+.012,.255,.06),.045,brass)
for x in [-.21,.21]:
 box('Handle bracket',(x,0,-.28),(.04,.04,.28),steel)
 cyl('Cross grip',(x-.068,0,-.42),(x+.068,0,-.42),.022,rubber,20)
 box('Shoulder support',(x,-.06,-.50),(.09,.07,.19),steel);box('Shoulder pad',(x,-.055,-.60),(.105,.095,.035),rubber)
for z,r in [(1,.06),(.30,.09)]:
 cyl('Offset sight bracket',(0,.13,z),(-.28,.13,z),.008,edge);cyl('Sight stalk',(-.28,.13,z),(-.28,.53,z),.007,edge);torus('Ring sight',(-.28,.55,z),r,.005,brass)
for x in [-.105,.105]:
 for z in [-.06,.13,.32]:cyl('Receiver rivet',(x-.008,.06,z),(x+.008,.06,z),.012,brass,8)
export('DeckGunBody');clear()
bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=12,radius=.82,location=v((0,0,0)));bpy.context.object.data.materials.append(steel)
for a in range(0,360,60):
 for y in [-.28,.37]:
  d=Vector((math.cos(math.radians(a)),y,math.sin(math.radians(a)))).normalized();cyl('Contact horn',d*.75,d*1.1,.075,brass,10);cyl('Horn nose',d*1.08,d*1.17,.045,rust,8)
torus('Equatorial seam',(0,0,0),.82,.024,rust,rotation=(0,0,0));cyl('Mooring eye',(0,-.82,0),(0,-1.06,0),.045,rust)
export('ContactMine');Path(__file__).with_name('defense-mesh-report.json').write_text(json.dumps(report,indent=2)+'\n');print(report)

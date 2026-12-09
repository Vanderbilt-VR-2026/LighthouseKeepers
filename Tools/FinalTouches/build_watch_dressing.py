"""Small authored belongings fitted to the existing bunk alcove, Blender 4.5 / metres.
Coordinates match KeeperBunks. No new lights, interaction, or navigation routes.
"""
import bpy,math,json
from mathutils import Vector
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Assets/WatchDemo/Resources/FinalTouches'
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def v(p):return Vector((p[0],-p[2],p[1]))
def mat(n,c):
 m=bpy.data.materials.new(n);m.diffuse_color=(*c,1);return m
wood=mat('Wood',(.3,.18,.085));brass=mat('Brass',(.54,.36,.12));cloth=mat('Wool',(.12,.19,.21));leather=mat('Leather',(.20,.12,.07));enamel=mat('Enamel',(.67,.70,.60));ink=mat('Ink',(.065,.075,.07))
def box(n,p,s,m,b=.006):
 bpy.ops.mesh.primitive_cube_add(size=1,location=v(p));o=bpy.context.object;o.name=n;o.scale=(s[0],s[2],s[1]);bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(m)
 if b:
  q=o.modifiers.new('Worn edge','BEVEL');q.width=b;q.segments=2;bpy.ops.object.modifier_apply(modifier=q.name)
 return o
def cyl(n,a,b,r,m,sides=12):
 a,b=v(a),v(b);d=b-a;bpy.ops.mesh.primitive_cylinder_add(vertices=sides,radius=r,depth=d.length,location=(a+b)/2);o=bpy.context.object;o.name=n;o.rotation_euler=d.to_track_quat('Z','Y').to_euler();o.data.materials.append(m)
 for f in o.data.polygons:f.use_smooth=len(f.vertices)==4
 return o
def line(n,pts,r,m):
 for a,b in zip(pts,pts[1:]):cyl(n,a,b,r,m)
def torus(n,p,r,t,m,axis='Y'):
 bpy.ops.mesh.primitive_torus_add(major_segments=24,minor_segments=8,location=v(p),major_radius=r,minor_radius=t);o=bpy.context.object;o.name=n;o.data.materials.append(m)
 if axis=='X':o.rotation_euler.y=math.pi/2
 for f in o.data.polygons:f.use_smooth=True
 return o
# Peg rail bolted to the wardrobe front; one coat and one empty wooden hanger.
box('Wardrobe peg rail',(-.574,2.04,-1.31),(.032,.08,.49),wood)
for z in [-1.45,-1.16]:
 cyl('Brass coat hook',(-.60,2.04,z),(-.69,2.04,z),.009,brass)
 line('Hanger hook',[(-.69,2.04,z),(-.69,2.075,z+.02),(-.69,2.05,z+.035),(-.69,1.98,z+.015)],.004,brass)
 line('Triangular oak hanger',[(-.69,1.97,z),(-.69,1.85,z-.14),(-.69,1.85,z+.14),(-.69,1.97,z)],.012,wood)
# A short wet-weather jacket, sewn panels with irregular heavy cloth folds.
levels=[(1.83,.16),(1.71,.16),(1.48,.145),(1.24,.155),(1.20,.16)]
verts=[]
for y,w in levels:
 for x in [-.72,-.68]:
  for zz in [-1,-.5,0,.5,1]:verts.append(v((x+.008*math.sin(zz*9+y*5),y,-1.45+zz*w)))
faces=[]
for j in range(len(levels)-1):
 for layer in [0,1]:
  for k in range(4):
   a=j*10+layer*5+k;faces.append((a,a+1,a+11,a+10))
 for k in [0,4]:a=j*10+k;faces.append((a,a+5,a+15,a+10))
mesh=bpy.data.meshes.new('Oilskin folded cloth');mesh.from_pydata(verts,[],faces);mesh.update();o=bpy.data.objects.new('Hung keeper jacket',mesh);bpy.context.collection.objects.link(o);o.data.materials.append(cloth)
for side in [-1,1]:
 cyl('Loose jacket sleeve',(-.70,1.78,-1.45+side*.14),(-.74,1.42,-1.45+side*.20),.044,cloth)
 box('Cuff stitching',(-.74,1.425,-1.45+side*.20),(.095,.016,.095),leather,.004)
for i in range(4):cyl('Oilskin button',(-.736,1.68-i*.11,-1.45),(-.741,1.68-i*.11,-1.45),.008,brass,10)
box('Pale repaired shoulder patch',(-.736,1.76,-1.54),(.006,.085,.065),enamel,.002)
# Two pairs of worn boots beneath the lower berth, inside the existing frame.
for z in [-.62,-.19]:
 for x in [-.29,.10]:
  box('Boot sole',(x,.044,z),(.14,.033,.26),ink,.016)
  box('Worn boot toe',(x,.10,z-.04),(.137,.10,.19),leather,.04)
  cyl('Boot upper',(x,.11,z+.05),(x,.27,z+.05),.062,leather,16)
  cyl('Boot dark opening',(x,.271,z+.05),(x,.275,z+.05),.047,ink,16)
# A narrow shelf at the lower bunk's head, held between the existing oak posts.
box('Bunk head shelf',(0,1.12,.92),(.91,.035,.22),wood)
for x in [-.40,.40]:line('Shelf angle bracket',[(x,1.10,1.025),(x,1.02,1.025),(x,1.10,.84)],.008,brass)
for x in [-.27,.27]:
 cyl('Enamel tea mug',(x,1.142,.92),(x,1.23,.92),.039,enamel,20)
 cyl('Tea surface',(x,1.232,.92),(x,1.235,.92),.032,ink,20)
 torus('Mug rolled rim',(x,1.232,.92),.036,.003,brass)
 torus('Mug handle',(x+.047,1.188,.92),.024,.006,enamel,'X')
# A miniature pair of keeper silhouettes, attached to a real cross rail.
box('Photo support rail',(0,1.39,1.038),(.96,.08,.027),wood)
box('Shared watch photograph frame',(0,1.39,1.010),(.25,.22,.024),wood)
box('Sepia photo backing',(0,1.39,.994),(.215,.185,.008),enamel,.001)
for x,h in [(-.052,.0),(.050,-.012)]:
 box('Photo uniform',(x,1.36+h,.987),(.066,.078,.004),cloth,.015)
 bpy.ops.mesh.primitive_uv_sphere_add(segments=12,ring_count=6,radius=1,location=v((x,1.422+h,.985)));o=bpy.context.object;o.name='Photo face';o.scale=(.022,.002,.026);o.data.materials.append(leather)
 box('Photo cap',(x,1.447+h,.982),(.052,.014,.004),ink,.003)
# Combine by material: six mesh renderers, no skinned meshes or particle effects.
for m in [wood,brass,cloth,leather,enamel,ink]:
 objects=[o for o in bpy.context.scene.objects if o.type=='MESH' and o.data.materials and o.data.materials[0]==m]
 bpy.ops.object.select_all(action='DESELECT')
 for o in objects:o.select_set(True)
 bpy.context.view_layer.objects.active=objects[0];bpy.ops.object.join();o=bpy.context.object;o.name='Belongings_'+m.name
 bpy.ops.object.transform_apply(location=False,rotation=True,scale=True)
 bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(island_margin=.02);bpy.ops.mesh.normals_make_consistent(inside=False) if hasattr(bpy.ops.mesh,'normals_make_consistent') else None;bpy.ops.object.mode_set(mode='OBJECT')
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
bpy.ops.wm.save_as_mainfile(filepath=str(Path(__file__).with_name('WatchBelongings.blend')))
bpy.ops.object.select_all(action='SELECT');bpy.ops.export_scene.fbx(filepath=str(OUT/'WatchBelongings.fbx'),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
report={'triangles':sum(sum(len(f.vertices)-2 for f in o.data.polygons) for o in meshes),'renderers':len(meshes),'scope':'Clothing and empty hanger on the wardrobe; two pairs of boots; two mugs and a framed pair of keepers. Fits existing bunk footprint.'}
Path(__file__).with_name('watch-belongings-report.json').write_text(json.dumps(report,indent=2)+'\n');print(report)

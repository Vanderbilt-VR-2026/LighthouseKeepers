"""Original low-poly receiving tray, folded telegram, clip and mechanical ENTER key."""
import bpy,math,json
from mathutils import Vector
from pathlib import Path
root=Path(__file__).resolve().parents[2];out=root/'Assets/WatchDemo/Resources/FinalTouches'
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def V(p):return Vector((p[0],-p[2],p[1]))
def mat(name,col):
 m=bpy.data.materials.new(name);m.diffuse_color=(*col,1);return m
tray=mat('Telegram tray enamel',(.26,.34,.33));brass=mat('Telegram brass',(.64,.48,.20));paper=mat('Telegram paper',(1,1,1));rubber=mat('Telegram key',(.35,.13,.08));body=[]
def box(name,p,s,m,group,angle=0):
 bpy.ops.mesh.primitive_cube_add(size=1,location=V(p));o=bpy.context.object;o.name=name;o.scale=(s[0],s[2],s[1]);bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.rotation_euler.x=math.radians(angle)
 o.data.materials.append(m);mod=o.modifiers.new('Rolled edge','BEVEL');mod.width=.003;mod.segments=2;bpy.ops.object.modifier_apply(modifier=mod.name);group.append(o);return o
box('Desk base',(0,.009,-.015),(.56,.018,.40),tray,body)
box('Rear folded support',(0,.045,.14),(.52,.07,.018),tray,body)
box('Inclined receiving plate',(0,.051,0),(.56,.009,.33),tray,body,-10)
for x in [-.265,.265]:box('Rolled tray edge',(x,.057,0),(.012,.014,.33),brass,body,-10)
box('Telegram retaining clip',(0,.083,.141),(.11,.012,.035),brass,body,-10)
box('Enter key socket',(0,.025,-.205),(.158,.028,.075),brass,body)
key=[];box('TelegramEnterKey',(0,.046,-.205),(.128,.024,.056),rubber,key)
# Slight curl in two corners, single front sheet plus a visible paper edge.
w=.52;h=.30;tilt=math.radians(10);pts=[]
for x,z in [(-w/2,-h/2),(w/2,-h/2),(w/2,h/2),(-w/2,h/2)]:pts.append(V((x,.058+math.sin(tilt)*z+(.0015 if x>0 and z>0 else 0),math.cos(tilt)*z)))
mesh=bpy.data.meshes.new('Telegram with crease UV');mesh.from_pydata(pts,[],[(0,3,2,1)]);mesh.update();o=bpy.data.objects.new('TelegramPaper',mesh);bpy.context.collection.objects.link(o);o.data.materials.append(paper)
uv=o.data.uv_layers.new(name='UVMap');lookup={0:(1,0),1:(0,0),2:(0,1),3:(1,1)}
for polygon in mesh.polygons:
 for loop in polygon.loop_indices:uv.data[loop].uv=lookup[mesh.loops[loop].vertex_index]
def join(objs,name):
 bpy.ops.object.select_all(action='DESELECT')
 for obj in objs:obj.select_set(True)
 bpy.context.view_layer.objects.active=objs[0];bpy.ops.object.join();obj=bpy.context.object;obj.name=name;bpy.context.scene.cursor.location=V((0,0,0));bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
 return obj
base=join(body,'TelegramTray');key=join(key,'TelegramEnterKey')
for obj in [base,key]:
 bpy.ops.object.select_all(action='DESELECT');obj.select_set(True);bpy.context.view_layer.objects.active=obj;bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(island_margin=.02);bpy.ops.object.mode_set(mode='OBJECT')
bpy.ops.wm.save_as_mainfile(filepath=str(Path(__file__).with_name('SaltwaterTelegram.blend')))
bpy.ops.object.select_all(action='SELECT');bpy.ops.export_scene.fbx(filepath=str(out/'SaltwaterTelegram.fbx'),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
tris=sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in bpy.context.scene.objects if o.type=='MESH')
Path(__file__).with_name('telegram-mesh-report.json').write_text(json.dumps({'triangles':tris,'width_m':.56,'depth_m':.415,'reference':'1940s telegram form; original artwork and tray'},indent=2)+'\n');print('TELEGRAM TRIANGLES',tris)

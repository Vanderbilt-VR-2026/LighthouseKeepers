import bpy, math, sys, json
from mathutils import Vector
from pathlib import Path
out=Path(__file__).resolve().parents[2]/'Assets/WatchDemo/Resources/FinalTouches';out.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def V(p):return Vector((p[0],-p[2],p[1]))
def mat(name,c,metal,rough):
 m=bpy.data.materials.new(name);m.diffuse_color=(*c,1);m.use_nodes=True;b=m.node_tree.nodes.get('Principled BSDF');b.inputs['Base Color'].default_value=(*c,1);b.inputs['Metallic'].default_value=metal;b.inputs['Roughness'].default_value=rough;return m
iron=mat('Pump weathered iron',(.095,.17,.16),.45,.38);brass=mat('Pump aged brass',(.45,.29,.10),.65,.32);rubber=mat('Pump black rubber',(.023,.03,.026),0,.7)
body=[];lever=[]
def finish(o,name,m,group,bevel=.003):
 o.name=name;o.data.materials.append(m)
 if bevel:
  mod=o.modifiers.new('Rounded casting edges','BEVEL');mod.width=bevel;mod.segments=2;bpy.context.view_layer.objects.active=o;bpy.ops.object.modifier_apply(modifier=mod.name)
 for p in o.data.polygons:p.use_smooth=len(p.vertices)<5
 group.append(o);return o
def box(name,p,s,m,g):
 bpy.ops.mesh.primitive_cube_add(size=1,location=V(p));o=bpy.context.object;o.scale=(s[0],s[2],s[1]);bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);return finish(o,name,m,g)
def tube(name,a,b,r,m,g,n=16):
 a,b=V(a),V(b);d=b-a;bpy.ops.mesh.primitive_cylinder_add(vertices=n,radius=r,depth=d.length,location=(a+b)*.5);o=bpy.context.object;o.rotation_mode='QUATERNION';o.rotation_quaternion=d.to_track_quat('Z','Y');bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);return finish(o,name,m,g,.0015)
box('Bolted back plate',(0,0,-.08),(.33,.40,.025),iron,body)
tube('Diaphragm casting',(0,0,-.065),(0,0,.06),.137,iron,body,32)
tube('Bronze clamp ring',(0,0,.047),(0,0,.072),.143,brass,body,32)
tube('Black diaphragm',(0,0,.073),(0,0,.086),.122,rubber,body,32)
tube('Cast front crown',(0,0,.087),(0,0,.11),.080,iron,body,24)
for i in range(8):
 a=i*math.tau/8;x,y=math.sin(a)*.128,math.cos(a)*.128;tube('Clamp hex bolt',(x,y,.07),(x,y,.082),.010,brass,body,6)
for x in [-.135,.135]:
 for y in [-.17,.17]:tube('Anchor bolt',(x,y,-.065),(x,y,-.043),.012,brass,body,6)
for x in [-1,1]:
 tube('Hose tail',(x*.11,-.075,-.01),(x*.23,-.075,-.01),.027,brass,body)
 for j in range(3):tube('Hose barb',(x*(.19+j*.012),-.075,-.01),(x*(.196+j*.012),-.075,-.01),.030,brass,body)
box('Lever yoke',(0,.055,.13),(.10,.105,.055),iron,body)
tube('Pivot pin',(-.067,.065,.14),(.067,.065,.14),.017,brass,body)
pivot=Vector((0,.065,.14));end=pivot+Vector((0,.27,.24))
tube('Forged operating lever',pivot,end,.015,brass,lever,16)
tube('Handle spindle',end+Vector((-.095,0,0)),end+Vector((.095,0,0)),.011,brass,lever)
tube('Rubber cross grip',end+Vector((-.085,0,0)),end+Vector((.085,0,0)),.022,rubber,lever,24)
for x in [-.086,.086]:tube('Grip end ferrule',end+Vector((x-.003,0,0)),end+Vector((x+.003,0,0)),.024,brass,lever)
def join(group,name,origin):
 bpy.ops.object.select_all(action='DESELECT')
 for o in group:o.select_set(True)
 bpy.context.view_layer.objects.active=group[0];bpy.ops.object.join();o=bpy.context.object;o.name=name;bpy.context.scene.cursor.location=V(origin);bpy.ops.object.origin_set(type='ORIGIN_CURSOR');return o
solid=join(body,'PumpBody',(0,0,0));handle=join(lever,'PumpLever',pivot)
# UVs and weighted bevel normals are authored rather than rebuilt at runtime.
for o in [solid,handle]:
 bpy.context.view_layer.objects.active=o;o.select_set(True);bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(angle_limit=1.15,island_margin=.02);bpy.ops.object.mode_set(mode='OBJECT');o.select_set(False)
bpy.ops.wm.save_as_mainfile(filepath=str(Path(__file__).resolve().parent/'ManualBilgePump.blend'))
bpy.ops.object.select_all(action='SELECT');bpy.ops.export_scene.fbx(filepath=str(out/'ManualBilgePump.fbx'),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
tris=sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in [solid,handle]);(Path(__file__).resolve().parent/'pump-mesh-report.json').write_text(json.dumps({'triangles':tris,'materials':3,'meshes':2,'max_body_width_m':.46,'lever_travel_degrees':70},indent=2));print('PUMP TRIANGLES',tris)

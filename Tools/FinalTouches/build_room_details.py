"""Original wall-mounted lighthouse stores. Blender 4.5, metres, four material batches per room.
No interactive-looking handles/buttons, no loose floor obstacles, no gallery additions.
"""
import bpy,math,json
from pathlib import Path
from mathutils import Vector
R=Path(__file__).resolve().parents[2];O=R/'Assets/WatchDemo/Resources/FinalTouches'
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def v(p):return Vector((p[0],-p[2],p[1]))
def material(n,c):
 m=bpy.data.materials.new(n);m.diffuse_color=(*c,1);return m
wood=material('Wood',(.30,.20,.12));metal=material('Brass',(.52,.34,.13));dark=material('Iron',(.15,.19,.20));cream=material('Enamel',(.66,.68,.57))
room=''
def cube(n,p,s,m,b=.004):
 bpy.ops.mesh.primitive_cube_add(size=1,location=v(p));o=bpy.context.object;o.name=room+'_'+n;o.scale=(s[0],s[2],s[1]);bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(m)
 if b:
  mod=o.modifiers.new('Rounded working edge','BEVEL');mod.width=b;mod.segments=1;bpy.ops.object.modifier_apply(modifier=mod.name)
 return o
def cyl(n,a,b,r,m,sides=12):
 a,b=v(a),v(b);d=b-a;bpy.ops.mesh.primitive_cylinder_add(vertices=sides,radius=r,depth=d.length,location=(a+b)/2);o=bpy.context.object;o.name=room+'_'+n;o.rotation_euler=d.to_track_quat('Z','Y').to_euler();o.data.materials.append(m)
 for f in o.data.polygons:f.use_smooth=len(f.vertices)==4
 return o
def pipe(n,pts,r,m):
 for a,b in zip(pts,pts[1:]):cyl(n,a,b,r,m,8)
def ring(n,p,r,t,m,axis='Z'):
 bpy.ops.mesh.primitive_torus_add(major_segments=24,minor_segments=6,location=v(p),major_radius=r,minor_radius=t);o=bpy.context.object;o.name=room+'_'+n;o.data.materials.append(m)
 if axis=='Z':o.rotation_euler.x=math.pi/2
 for f in o.data.polygons:f.use_smooth=True
 return o
def shelf(y,w=.88):
 cube('oak mounting board',(0,y+.19,.026),(w,.44,.042),wood)
 cube('shelf',(0,y,.17),(w,.032,.30),wood)
 cube('retaining lip',(0,y+.04,.315),(w,.07,.018),metal)
 for x in [-w*.39,w*.39]:
  pipe('braced shelf',[(x,y-.13,.035),(x,y-.02,.29),(x,y-.02,.035)],.009,metal)
  for yy in [y-.10,y+.32]:cyl('mount bolt',(x,yy,.044),(x,yy,.054),.012,metal,8)
room='PlumbingStores';shelf(1.10)
for i,x in enumerate([-.25,0,.25]):
 cyl('peg',(x,1.44,.043),(x,1.44,.12),.009,metal)
 ring('spare flange',(x,1.36,.125),.069,.020,metal)
 for j in range(4):
  a=j*math.pi/2;cyl('flange bolt',(x+.068*math.cos(a),1.36+.068*math.sin(a),.144),(x+.068*math.cos(a),1.36+.068*math.sin(a),.156),.008,dark,6)
for x in [-.27,-.12,.03]:
 cyl('packed coupling',(x,1.12,.19),(x,1.22,.19),.044,dark)
 ring('coupling thread',(x,1.225,.19),.043,.006,metal,'Y')
cube('gasket storage tin',(.26,1.165,.20),(.19,.09,.18),cream)
for k in range(3):ring('rolled gasket',(.23+k*.027,1.23,.20),.032,.004,dark,'Y')
# A short secured hose coil with both tails clipped to its rack.
for j in range(3):ring('drain hose loop',(-.23,.70,.09+j*.021),.16-j*.018,.013,dark)
for x in [-.38,-.08]:pipe('hose retaining strap',[(x,.83,.02),(x,.83,.155),(x,.77,.155)],.008,metal)
room='EngineStores';shelf(1.25)
# Oil tins have crimped seams and caps; stored parts, not a second fuel interaction.
for x,h in [(-.27,.22),(-.06,.17)]:
 cyl('oil tin',(x,1.27,.17),(x,1.27+h,.17),.064,cream,16)
 for y in [1.28,1.27+h]:ring('crimped tin edge',(x,y,.17),.062,.005,metal,'Y')
 cyl('sealed oil cap',(x,1.27+h,.17),(x,1.30+h,.17),.021,dark)
 cube('tin embossed stripe',(x,1.35,.234),(.067,.035,.003),metal,.001)
cube('spares tray',(.23,1.32,.19),(.26,.10,.18),wood)
for x in [.15,.23,.31]:
 cyl('spare cartridge fuse',(x,1.375,.14),(x,1.375,.25),.014,cream,10)
 for z in [.14,.24]:cyl('fuse brass cap',(x,1.375,z),(x,1.375,z+.012),.015,metal,10)
for j in range(3):ring('stowed drive belt',(.20,.91,.07+j*.018),.15-j*.012,.011,dark)
cyl('belt hook',(.20,1.07,.025),(.20,1.07,.15),.009,metal)
# Fixed thermometric inspection plate; no extra UI or misleading controls.
cube('temperature instrument back',(-.25,.89,.05),(.15,.30,.025),metal)
cube('cream scale',(-.25,.89,.065),(.10,.25,.008),cream,.002)
cyl('temperature tube',(-.25,.80,.077),(-.25,.99,.077),.007,dark,8)
for j in range(7):cube('scale mark',(-.275,.81+j*.027,.078),(.028 if j%2==0 else .018,.003,.002),dark,0)
room='BedroomStores';shelf(1.12,.92)
for i in range(4):
 x=-.31+i*.055;h=.18+i*.018
 cube('cloth bound book',(x,1.14+h/2,.17),(.048,h,.16),dark if i%2 else wood)
 cube('book spine band',(x,1.17,.254),(.041,.012,.004),metal,.001)
cyl('tea caddy',(.02,1.14,.17),(.02,1.31,.17),.064,cream,16)
ring('caddy lid',(.02,1.31,.17),.063,.005,metal,'Y')
cube('folded linen',(.28,1.165,.19),(.22,.05,.20),cream,.009)
cube('folded linen top',(.28,1.207,.19),(.20,.035,.18),cream,.008)
# Clock face and hands are physical geometry, without an emissive sign.
cyl('clock rim',(.23,1.60,.02),(.23,1.60,.075),.13,metal,24)
cyl('clock face',(.23,1.60,.076),(.23,1.60,.081),.115,cream,24)
for j in range(12):
 a=2*math.pi*j/12
 cyl('clock hour mark',(.23+.096*math.sin(a),1.60+.096*math.cos(a),.083),(.23+.096*math.sin(a),1.60+.096*math.cos(a),.086),.005,dark,6)
pipe('clock hands',[(.17,1.65,.088),(.23,1.60,.088),(.23,1.69,.088)],.004,dark)
room='HouseStores';shelf(1.08,.92)
# Kettle beside paired tea cups; a relief crew's meal shelf, off the tool bench.
cyl('kettle lower',(-.20,1.10,.18),(-.20,1.25,.18),.088,dark,20)
cyl('kettle shoulder',(-.20,1.25,.18),(-.20,1.28,.18),.072,dark,20)
cyl('kettle lid',(-.20,1.28,.18),(-.20,1.29,.18),.06,metal,20)
cyl('lid knob',(-.20,1.29,.18),(-.20,1.32,.18),.017,dark)
pipe('kettle spout',[(-.13,1.15,.18),(-.07,1.20,.18),(-.03,1.27,.18)],.021,metal)
pipe('kettle handle',[(-.29,1.21,.18),(-.32,1.36,.18),(-.28,1.40,.18),(-.13,1.40,.18),(-.10,1.36,.18),(-.11,1.21,.18)],.012,dark)
for x in [.15,.31]:
 cyl('crew cup',(x,1.10,.18),(x,1.18,.18),.037,cream,16)
 cyl('dark tea',(x,1.181,.18),(x,1.184,.18),.031,dark,16)
 ring('rolled cup rim',(x,1.184,.18),.035,.003,metal,'Y')
 ring('cup handle',(x+.044,1.14,.18),.020,.005,cream)
# Wall rack above it holds rolled charts (no new readable objectives).
for x in [-.24,0,.24]:
 cyl('rolled chart',(x,1.44,.11),(x,1.75,.11),.034,cream,12)
 ring('chart tie',(x,1.60,.11),.035,.006,metal,'Y')
for y in [1.47,1.68]:cube('chart retaining rail',(0,y,.15),(.76,.028,.022),wood)
report=[]
for name in ['PlumbingStores','EngineStores','BedroomStores','HouseStores']:
 objects=[o for o in bpy.context.scene.objects if o.name.startswith(name+'_')]
 for m in [wood,metal,dark,cream]:
  selected=[o for o in bpy.context.scene.objects if o.name.startswith(name+'_') and o.type=='MESH' and o.data.materials[0]==m]
  if not selected:continue
  bpy.ops.object.select_all(action='DESELECT')
  for o in selected:o.select_set(True)
  bpy.context.view_layer.objects.active=selected[0];bpy.ops.object.join();o=bpy.context.object;o.name=name+'_'+m.name
  bpy.context.scene.cursor.location=(0,0,0);bpy.ops.object.origin_set(type='ORIGIN_CURSOR');bpy.ops.object.transform_apply(location=False,rotation=True,scale=True)
  bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(island_margin=.02);bpy.ops.object.mode_set(mode='OBJECT')
 bpy.ops.object.select_all(action='DESELECT')
 objects=[o for o in bpy.context.scene.objects if o.name.startswith(name+'_')]
 for o in objects:o.select_set(True)
 bpy.ops.export_scene.fbx(filepath=str(O/(name+'.fbx')),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_anim=False,add_leaf_bones=False)
 report.append({'asset':name,'triangles':sum(sum(len(f.vertices)-2 for f in o.data.polygons) for o in objects),'renderers':len(objects)})
Path(__file__).with_name('room-details-report.json').write_text(json.dumps(report,indent=2)+'\n');print(report)

"""Blender-authored historical keeper. Reuses the CC0 head and proven 51-bone exporter.
Run Blender --background --factory-startup --threads 4 --python this_file.py.
The old fisherman art remains untouched. Native skin imports without Blender installed.
"""
from pathlib import Path
import sys, math, json, importlib.util, re
import bpy
from mathutils import Vector
HERE=Path(__file__).resolve().parent
sys.path.insert(0,str(HERE))
import build_reference_fisherman as F
import export_fisherman_skin as E
M=F.M; ROOT=F.ROOT
ART=ROOT/'Assets/Art/Avatars/HarborKeeper'; OUT=ROOT/'artifacts/Avatars/HarborKeeper'
F.ART=M.ART=ART; F.OUT=OUT


def box(name,p,size,mat,region='Body',weights=F.body_weights):
    return F.keep(M.box(name,p,size,mat),region,weights)


def band(name,levels,mat,region,weights,sides=32):
    return F.keep(M.rings(name,levels,mat,sides),region,weights)


def cap():
    # Hardhat is the shared working-lamp fitting, attached at runtime to the head.
    for side in (-1,1):
        F.ellipsoid('Grey temple',(side*.076,1.691,-.012),(.012,.037,.053),'Hair','Head',{'Head':1},16,8)


def expressive_face():
    F.face()
    # Fitted, low moustache follows the upper lip, below the nostrils.
    from mathutils.bvhtree import BVHTree
    head=next(o for o in F.OBJECTS if o.name=='Anatomical fisherman head')
    tree=BVHTree.FromPolygons([Vector(M.unity(head.matrix_world@v.co)) for v in head.data.vertices],[list(f.vertices) for f in head.data.polygons])
    for ob in list(F.OBJECTS):
        if ob.name.startswith('Moustache'):
            F.OBJECTS.remove(ob);bpy.data.objects.remove(ob,do_unlink=True)
    for side in (-1,1):
        points=[]
        for i in range(11):
            x=side*(.002+.028*i/10);y=1.609-.005*i/10
            hit=tree.ray_cast(Vector((x,y,.2)),Vector((0,0,-1)))
            if hit[0] is not None:points.append((x,y,hit[0].z+.0028))
        F.line('Fitted silver moustache',points,.0036,'Hair','Head',{'Head':1},8)
    # Subtle crow's feet use the actual face surface, not floating cheek marks.
    for side in (-1,1):
        for row in range(2):
            points=[]
            for i in range(5):
                x=side*(.046+.013*i/4);y=1.657-row*.005-i*.001
                hit=tree.ray_cast(Vector((x,y,.2)),Vector((0,0,-1)))
                if hit[0] is not None:points.append((x,y,hit[0].z+.0004))
            F.line('Aged eye crease',points,.00045,'SkinShade','Head',{'Head':1},4)
    # Anatomical eyelids remain on the head; iris and sclera rotate inside their sockets.
    for ob in F.OBJECTS:
        if ob.name.startswith(('Eye white','Iris','Pupil')):
            x=sum(M.unity(ob.matrix_world@v.co)[0] for v in ob.data.vertices)/len(ob.data.vertices)
            joint='EyeL' if x<0 else 'EyeR'
            for g in list(ob.vertex_groups):
                if not g.name.startswith('VIS_'):ob.vertex_groups.remove(g)
            ob.vertex_groups.new(name=joint).add(list(range(len(ob.data.vertices))),1,'REPLACE')
        if ob.name == 'Anatomical fisherman head':
            jaw=ob.vertex_groups.get('Jaw') or ob.vertex_groups.new(name='Jaw')
            for v in ob.data.vertices:
                x,y,z=M.unity(ob.matrix_world@v.co)
                if y<1.600 and y>1.55 and z>-.02:
                    w=max(0,min(1,(1.600-y)/.003))*max(0,min(1,(z+.02)/.055))
                    if w>0:
                        for g in list(v.groups):
                            group=ob.vertex_groups[g.group]
                            if not group.name.startswith('VIS_'):group.remove([v.index])
                        jaw.add([v.index],w,'REPLACE');ob.vertex_groups['Head'].add([v.index],1-w,'REPLACE')
    # A fitted full beard is an optional mesh group. Both roles share one atlas;
    # the Machinist export removes this group and keeps the silver moustache.
    head=next(o for o in F.OBJECTS if o.name=='Anatomical fisherman head')
    beard=next(o for o in F.OBJECTS if o.name=='Fitted beard')
    beard.vertex_groups.new(name='VIS_Beard').add(list(range(len(beard.data.vertices))),1,'REPLACE')
    jaw=beard.vertex_groups.new(name='Jaw')
    for v in beard.data.vertices:
        x,y,z=M.unity(v.co)
        # Keep the lips uncovered for the existing possession/revive animation.
        if z>.005:
            z+=.003+.009*max(0,1-abs(x)/.075)*max(0,min(1,(1.61-y)/.07))
        v.co=M.u((x,y,z))
        if y<1.60:
            beard.vertex_groups['Head'].remove([v.index]);jaw.add([v.index],1,'REPLACE')
    import bmesh
    bm=bmesh.new();bm.from_mesh(beard.data)
    bmesh.ops.delete(bm,geom=[v for v in bm.verts if abs(M.unity(v.co)[0])<.044 and M.unity(v.co)[1]>1.588],context='VERTS');bm.to_mesh(beard.data);bm.free()
    # Mouth interior is concealed by the closed lips, exposed by the lowered jaw.
    F.ellipsoid('Mouth interior',(0,1.585,.050),(.020,.018,.010),'Mouth','Head',{'Head':1},20,12)
    from mathutils.bvhtree import BVHTree
    skin_tree=BVHTree.FromPolygons([Vector(M.unity(head.matrix_world@v.co)) for v in head.data.vertices],[list(f.vertices) for f in head.data.polygons])
    for side,joint in ((-1,'EyeL'),(1,'EyeR')):
        x=side*.030775
        F.BONES[joint]=((x,1.665,.064535),(x,1.685,.064535),'Head')
        tear='TearL' if side<0 else 'TearR'
        F.BONES[tear]=((x,1.651,.076),(x,1.621,.071),'Head')
        points=[]
        for i in range(13):
            y=1.654-i*.0038
            hit=skin_tree.ray_cast(Vector((x,y,.2)),Vector((0,0,-1)))
            if hit[0] is not None:points.append((x,y,hit[0].z+.002))
        F.line('Dark tear trail',points,.0032,'Tear','Head',{tear:1},6)
        # Tiny iris spokes and corneal highlight stay with the moving eyeball.
        for i in range(16):
            a=i*math.pi/8
            F.line('Iris fibre',[(x+math.cos(a)*r,1.665+math.sin(a)*r,.080) for r in (.0036,.0052)],.00018,'IrisLight','Head',{joint:1},4)
        F.ellipsoid('Eye catchlight',(x-.0018,1.668,.0804),(.0008,.0008,.0004),'EyeWhite','Head',{joint:1},8,6)
    F.BONES['Jaw']=((0,1.618,.015),(0,1.58,.04),'Head')


def clothes():
    F.LEVELS=[(.84,.180,.111),(1.02,.181,.112),(1.18,.180,.112),(1.35,.211,.105),(1.43,.177,.091),(1.49,.062,.053)]
    band('Wool shirt',F.LEVELS,'Knit','Body',F.body_weights)
    F.patch('Blue shirt front',0,1.398,.119,.19,'Scarf',.006)
    # Closed double-breasted navy jacket, opening only at the shirt and tie.
    vs=[];fs=[];rows=25;n=40
    for j in range(rows):
        y=.82+.66*j/(rows-1);rx,rz=F.profile(max(.84,y));rx+=.009;rz+=.009
        gap=max(0,(y-1.285)/.195)*.56
        for i in range(n):
            a=math.pi/2+gap+(2*math.pi-2*gap)*i/(n-1)
            ripple=.0015*math.sin(j*1.4+i*.7)
            vs.append(((rx+ripple)*math.cos(a),y,(rz+ripple)*math.sin(a)))
    for j in range(rows-1):
        for i in range(n-1):
            a=j*n+i;fs.append((a,a+n,a+n+1,a+1))
    F.custom('Double-breasted navy jacket',vs,fs,'Oilskin','Body',F.body_weights)
    for side,index in ((-1,0),(1,n-1)):
        F.line('Tailored jacket edge',[vs[j*n+index] for j in range(rows)],.0016,'Trim','Body',F.body_weights,6)
        lapel=[(side*.052,1.477,.069),(side*.132,1.423,.108),(side*.094,1.365,.124),(side*.061,1.285,.132),(side*.04,1.392,.121)]
        F.custom('Notched navy lapel',lapel,[(0,1,2,3,4)],'Trim','Body',F.body_weights)
        F.patch('Jacket welt pocket',side*.130,.956,.083,.024,'Trim',.020)
        for y in (1.10,1.20,1.30):
            x=side*.068;F.ellipsoid('Brass uniform button',(x,y,F.front(x,y,.023)),(.007,.007,.004),'Metal','Body',F.body_weights,12,8)
    band('Blue shirt collar',[(1.47,.069,.061),(1.515,.062,.057),(1.551,.056,.052)],'Scarf','Body',{'Neck':1},24)
    for side in (-1,1):
        F.custom('Shirt collar point',[(side*.006,1.53,.058),(side*.055,1.505,.052),(side*.038,1.46,.084)],[(0,1,2)],'Scarf','Body',{'Neck':1})
    F.ellipsoid('Black tie knot',(0,1.493,.068),(.012,.016,.005),'Ink','Body',{'Neck':1},12,8)
    F.patch('Black keeper tie',0,1.397,.025,.174,'Ink',.022)
    # Closed belt kit is dress, not a pretend held gameplay tool.
    band('Worn leather belt',[(1.013,.197,.130),(1.047,.195,.129)],'LeatherSeam','Body',{'Hips':1})
    box('Belt buckle',(0,1.030,.134),(.045,.035,.008),'Metal','Body',{'Hips':1})
    box('Belt buckle hole',(0,1.030,.140),(.031,.021,.003),'Ink','Body',{'Hips':1})
    box('Weatherproof belt pouch',(.174,.947,.093),(.075,.112,.053),'LeatherSeam','Body',{'Hips':1})
    box('Pouch flap',(.174,1.005,.111),(.080,.025,.034),'Leather','Body',{'Hips':1})



def legs():
    for s,label in ((-1,'Left'),(1,'Right')):
        centres=[];radii=[]
        for i in range(21):
            t=i/20;centres.append((s*(.09+.01*t),.99-.75*t,.004*math.sin(math.pi*t)))
            r=.089-.034*t+.005*math.sin(t*math.pi);radii.append((r,r*.96))
        def weights(p,l=label):
            t=max(0,min(1,(.62-p[1])/.14));return {l+'UpperLeg':1-t,l+'LowerLeg':t}
        F.tube(label+' canvas overall leg',centres,radii,'Canvas','Legs',weights,16,.035)
        F.tube(label+' rolled trouser cuff',[(s*.1,.24,0),(s*.1,.272,0)],[(.061,.06),(.062,.06)],'Seams','Legs',{label+'LowerLeg':1},16)
        F.tube(label+' ankle boot shaft',[(s*.1,.12,0),(s*.1,.20,0),(s*.1,.255,0)],[(.061,.064),(.062,.058),(.063,.06)],'Rubber','Boots',{label+'LowerLeg':1},16,.02)
        F.ellipsoid(label+' leather work boot',(s*.1,.079,.067),(.069,.069,.136),'Rubber','Boots',{label+'Foot':1},20,10)
        F.ellipsoid(label+' sole',(s*.1,.031,.073),(.071,.023,.139),'Sole','Boots',{label+'Foot':1},20,8)
        for z in (.01,.055,.10,.15):box(label+' tread',(s*.1,.015,z),(.12,.012,.019),'Sole','Boots',{label+'Foot':1})
        for y,z in ((.143,.091),(.160,.071),(.180,.052)):
            F.line(label+' boot lacing',[(s*.1-.024,y,z),(s*.1+.024,y,z+.002)],.0017,'Seams','Boots',{label+'Foot':1})


def studio(obj,rig,images):
    scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=20
    scene.render.resolution_x=800;scene.render.resolution_y=1100;scene.render.resolution_percentage=100
    scene.world.color=(.19,.19,.19)
    bpy.ops.object.camera_add(location=M.u((2.4,1.3,5)))
    camera=bpy.context.object;camera.data.type='ORTHO';camera.data.ortho_scale=2.04;scene.camera=camera
    camera.rotation_euler=(M.u((0,.96,0))-camera.location).to_track_quat('-Z','Y').to_euler()
    for pos,power,size in [((-2,3,3),450,3),((2,2,2),230,3),((0,3,-2),300,2)]:
        bpy.ops.object.light_add(type='AREA',location=M.u(pos));l=bpy.context.object;l.data.energy=power;l.data.size=size
        l.rotation_euler=(M.u((0,1,0))-l.location).to_track_quat('-Z','Y').to_euler()
    for im in images.values():im.pack()
    source=ROOT/'SourceArt/Avatars';source.mkdir(parents=True,exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(source/'HarborKeeper.blend'))
    for name,p in [('front',(0,.96,5)),('side',(5,.96,0)),('back',(0,.96,-5)),('three-quarter',(2.7,1.1,5))]:
        camera.location=M.u(p);camera.rotation_euler=(M.u((0,.96,0))-camera.location).to_track_quat('-Z','Y').to_euler()
        scene.render.filepath=str(OUT/(name+'.png'));bpy.ops.render.render(write_still=True)


def export_unity_skin(obj,rig,path):
    result=E.export_skin(obj,rig,path)
    path.write_text(json.dumps(result,separators=(',',':'))+'\n')
    return result


def main():
    bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
    M.directory(ART);OUT.mkdir(parents=True,exist_ok=True)
    colours={'Skin':((.67,.49,.38),.64),'SkinShade':((.42,.29,.23),.7),'Oilskin':((.035,.063,.105),.82),'Trim':((.055,.085,.13),.76),
       'Canvas':((.040,.066,.105),.90),'Seams':((.10,.13,.17),.85),'Hair':((.60,.59,.53),.9),
       'EyeWhite':((.75,.73,.66),.35),'Iris':((.20,.29,.28),.3),'Ink':((.035,.043,.045),.65),
       'Knit':((.035,.060,.10),.9),'Scarf':((.29,.43,.58),.85),'Leather':((.50,.33,.18),.63),
       'LeatherSeam':((.23,.14,.08),.7),'Rubber':((.095,.09,.07),.62),'Sole':((.033,.034,.03),.85),
       'Mouth':((.055,.012,.015),.5),'Tear':((.17,.012,.014),.22),'IrisLight':((.33,.38,.24),.3),
       'Metal':((.49,.36,.17),.38),'Helmet':((.25,.29,.23),.64)}
    M.MATERIALS={n:F.surface(n,c,r,.13,.001 if n not in ('EyeWhite','Iris','Skin') else .0002) for n,(c,r) in colours.items()}
    expressive_face();cap();clothes();F.arms_and_hands();legs()
    # The sleeve itself overlaps the jacket shoulder. Detached sphere caps read as armour.
    for ob in list(F.OBJECTS):
        if 'rounded shoulder' in ob.name:
            F.OBJECTS.remove(ob);bpy.data.objects.remove(ob,do_unlink=True)
    # Weld the sleeve roots into the inner torso, keeping the open jacket/bib layered above.
    for sign,label in ((-1,'Left'),(1,'Right')):
        F.ellipsoid(label+' jacket shoulder',(sign*.190,1.398,0),(.064,.056,.067),'Oilskin','Arms',{'Chest':.55,label+'UpperArm':.45},16,10)
    F.blend_coat_shoulders({'Wool shirt','Left rain sleeve','Right rain sleeve','Left jacket shoulder','Right jacket shoulder'})
    shirt=next(o for o in F.OBJECTS if o.name=='Continuous coat and sleeves')
    for v in shirt.data.vertices:
        x,y,z=M.unity(v.co);blend=max(0,min(1,(abs(x)-.125)/.12));bend=max(0,min(1,(1.27-y)/.16))
        weights={n:w*(1-blend) for n,w in F.body_weights((x,y,z)).items()};side='Left' if x<0 else 'Right'
        weights[side+'UpperArm']=blend*(1-bend);weights[side+'LowerArm']=blend*bend
        for group in shirt.vertex_groups:
            if not group.name.startswith('VIS_'):group.remove([v.index])
        for name,w in weights.items():
            if w>.00001:(shirt.vertex_groups.get(name) or shirt.vertex_groups.new(name=name)).add([v.index],w,'REPLACE')
    # Trim the CC0 head's shoulder remnant below the covered scarf seam.
    import bmesh
    head=next(o for o in F.OBJECTS if o.name=='Anatomical fisherman head')
    bm=bmesh.new();bm.from_mesh(head.data)
    bmesh.ops.delete(bm,geom=[v for v in bm.verts if M.unity(v.co)[1]<1.537],context='VERTS');bm.to_mesh(head.data);bm.free()
    # Fit the hidden neck stump inside the scarf instead of leaving the source head's broad nape.
    for v in head.data.vertices:
        x,y,z=M.unity(v.co)
        blend=max(0,min(1,(1.590-y)/.043))
        if blend>0:
            radius=((x/.048)**2+(z/.046)**2)**.5
            scale=1/max(1,radius)
            v.co=M.u((x*(1-blend+blend*scale),y,z*(1-blend+blend*scale)))
    obj=F.join_and_unwrap();obj.name='HarborKeeper_Skin'
    images=F.bake(obj,resolution=1024);F.unity_material()
    # The old material template now has world textures. Replace all texture slots explicitly.
    mat=ART/'FishermanSurface.mat';s=mat.read_text()
    for prop,kind in [('_BaseMap','Albedo'),('_MainTex','Albedo'),('_BumpMap','Normal'),('_MetallicGlossMap','Smoothness')]:
        s=re.sub(r'(- '+prop+r':\n        m_Texture:) \{[^}]*\}',r'\1 {fileID: 2800000, guid: '+M.guid(ART/('Fisherman_'+kind+'.png'))+', type: 3}',s)
    s=re.sub(r'(- _OcclusionMap:\n        m_Texture:) \{[^}]*\}',r'\1 {fileID: 0}',s)
    s=s.replace('  - _OCCLUSIONMAP\n','').replace('- _Cull: 0','- _Cull: 2');mat.write_text('\n'.join(l.rstrip() for l in s.splitlines())+'\n')
    rig=F.skeleton();rig.name='HarborKeeper_Rig';facts=F.rig_checks(obj,rig)
    for name in ('TearL','TearR'):rig.pose.bones[name].scale=(.001,.001,.001)
    path=ART/'HarborKeeperRig.bytes';result=export_unity_skin(obj,rig,path);M.meta(path,'TextScriptImporter')
    machinist=obj.copy();machinist.data=obj.data.copy();bpy.context.collection.objects.link(machinist)
    beard_group=machinist.vertex_groups['VIS_Beard'].index
    excluded={v.index for v in machinist.data.vertices if any(g.group==beard_group and g.weight>.99 for g in v.groups)}
    bm=bmesh.new();bm.from_mesh(machinist.data);bm.verts.ensure_lookup_table()
    bmesh.ops.delete(bm,geom=[bm.verts[i] for i in excluded],context='VERTS');bm.to_mesh(machinist.data);bm.free()
    machinist_path=ART/'HarborMachinistRig.bytes';export_unity_skin(machinist,rig,machinist_path);M.meta(machinist_path,'TextScriptImporter');bpy.data.objects.remove(machinist,do_unlink=True)
    # First-person mesh has no head or duplicated gloves. Same bone/pose solver, visual only.
    local=obj.copy();local.data=obj.data.copy();bpy.context.collection.objects.link(local)
    hidden={local.vertex_groups[n].index for n in ('VIS_Head','VIS_Hands')}
    excluded={v.index for v in local.data.vertices if any(g.group in hidden and g.weight>.99 for g in v.groups) or M.unity(v.co)[1]>1.45}
    bm=bmesh.new();bm.from_mesh(local.data);bm.verts.ensure_lookup_table()
    bmesh.ops.delete(bm,geom=[bm.verts[i] for i in excluded],context='VERTS');bm.to_mesh(local.data);bm.free()
    bm=bmesh.new();bm.from_mesh(local.data)
    # Capped belts/torso volumes must not become a dinner-plate in a downward local view.
    bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.calc_center_median().z>.995 and abs(f.normal.z)>.8],context='FACES');bm.to_mesh(local.data);bm.free()
    body=ART/'HarborKeeperBody.bytes';export_unity_skin(local,rig,body);M.meta(body,'TextScriptImporter');bpy.data.objects.remove(local,do_unlink=True)
    facts.update(unityVertices=len(result['vertices'])//3,materials=1,textureSize=1024)
    (OUT/'model-checks.json').write_text(json.dumps(facts,indent=2));print(facts,flush=True)
    mat=ART/'FishermanSurface.mat'
    prefab=ROOT/'Assets/Prefabs/Avatars/PF_HarborKeeper.prefab'
    text=(ROOT/'Assets/Prefabs/Avatars/PF_RiggedFisherman.prefab').read_text().replace('PF_RiggedFisherman','PF_HarborKeeper')
    text=text.replace('8f87e5cf65da5a0989d9b2f904112177',M.guid(path)).replace('2ab83fbafb6454e18ccde64c4cbbbf6d',M.guid(mat))
    text+='  plantedFootRotation: 1\n  maximumLegStretch: 1.06\n'
    prefab.write_text(text);M.meta(prefab,'PrefabImporter')
    resource=ROOT/'Assets/Prefabs/Avatars/Resources';M.directory(resource)
    machinist_prefab=resource/'PF_HarborMachinist.prefab'
    machinist_prefab.write_text(text.replace('PF_HarborKeeper','PF_HarborMachinist').replace(M.guid(path),M.guid(machinist_path)));M.meta(machinist_prefab,'PrefabImporter')
    body_prefab=resource/'PF_HarborKeeperBody.prefab'
    body_prefab.write_text(text.replace('PF_HarborKeeper','PF_HarborKeeperBody').replace(M.guid(path),M.guid(body))+'  bodyBehindEyes: 0.18\n')
    M.meta(body_prefab,'PrefabImporter')
    for meta in ART.glob('*.png.meta'):
        s=meta.read_text();s=s.replace('maxTextureSize: 2048','maxTextureSize: 1024')
        # Android ASTC, mipmapped; normals use 4x4, colour/data use 6x6.
        fmt=48 if '_Normal.' in meta.name else 50
        block=f'  - serializedVersion: 3\n    buildTarget: Android\n    maxTextureSize: 1024\n    resizeAlgorithm: 0\n    textureFormat: {fmt}\n    textureCompression: 1\n    compressionQuality: 50\n    crunchedCompression: 0\n    allowsAlphaSplitting: 0\n    overridden: 1\n    androidETC2FallbackOverride: 0\n    forceMaximumCompressionQuality_BC6H_BC7: 0\n'
        s=re.sub(r'  - serializedVersion: \d+\n    buildTarget: Android\n.*?(?=  - serializedVersion:|  spriteSheet:)', '',s,flags=re.S);s=s.replace('  spriteSheet:',block+'  spriteSheet:');meta.write_text(s)
    studio(obj,rig,images)

if __name__=='__main__':main()

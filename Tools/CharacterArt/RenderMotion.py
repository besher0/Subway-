import bpy, json, math
from mathutils import Vector, Matrix
from pathlib import Path
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
scene=bpy.context.scene
scene.render.engine='CYCLES';scene.cycles.device='CPU';scene.cycles.samples=10;scene.cycles.use_denoising=False
scene.render.resolution_x=384;scene.render.resolution_y=480;scene.render.resolution_percentage=100
scene.render.image_settings.file_format='JPEG';scene.render.image_settings.quality=86
scene.world.color=(.18,.18,.18)
scene.view_settings.view_transform='AgX'
def look(o,p):o.rotation_euler=(Vector(p)-o.location).to_track_quat('-Z','Y').to_euler()
def light(name,where,power,size,color):
 data=bpy.data.lights.new(name,'AREA');data.energy=power;data.shape='DISK';data.size=size;data.color=color
 o=bpy.data.objects.new(name,data);scene.collection.objects.link(o);o.location=where;look(o,(0,0,1.1))
light('Key',(-2.2,-3,3.8),460,3,(1,.85,.66));light('Fill',(2,-2.5,2.4),290,2.5,(.77,.88,1));light('Rim',(1,2,2.9),550,2,(1,.67,.40))
cam=bpy.data.objects.new('Camera',bpy.data.cameras.new('Camera'));scene.collection.objects.link(cam);scene.camera=cam;cam.data.type='ORTHO';cam.data.ortho_scale=2.16;cam.location=(3.7,5.7,3.2);look(cam,(0,0,.92))
def mat(name,c):
 m=bpy.data.materials.new(name);m.diffuse_color=(*c,1);m.use_nodes=True;p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Base Color'].default_value=(*(x**2.2 for x in c),1);p.inputs['Roughness'].default_value=.78;return m
bpy.ops.mesh.primitive_plane_add(size=200);floor=bpy.context.object;floor.data.materials.append(mat('warm slate',(.085,.075,.062)));floor.location.z=-.015
def rot(x=0,y=0,z=0):return Matrix.Rotation(math.radians(z),3,'Z')@Matrix.Rotation(math.radians(y),3,'Y')@Matrix.Rotation(math.radians(x),3,'X')
for pose in range(3):
 variant=0
 phase=1.36;run,tuck,duck=[float(j==pose)for j in range(3)]
 d=json.loads(Path(f'human-output/Runner{variant}.json').read_text())
 h=[Vector(p)for p in d['heads']];t=[];rr=[]
 for i,(name,parent)in enumerate(zip(d['bones'],d['parents'])):
  side=1 if name.endswith('.L') else -1
  local=rot()
  s=side
  v=s*math.sin(phase);rec=max(0,s*math.cos(phase))
  k=0 if s==1 else 1
  if name=='root':local=rot(3*run-9*duck,4*math.sin(phase)*run)
  elif name=='spine03':local=rot(7+8*tuck+34*duck,-9*math.sin(phase)*run,2*math.sin(phase)*run)
  elif name=='spine01':local=rot(10*duck)
  elif name=='head':local=rot(-6-22*duck-6*tuck,4*math.sin(phase)*run)
  elif name.startswith('upperleg01'):local=rot(run*(-36*v-10)+tuck*[-62,-18][k]+duck*[-66,-74][k],0,-s*6)
  elif name.startswith('lowerleg01'):local=rot(run*(9+60*rec+13*max(0,-v))+tuck*[67,82][k]+duck*[14,118][k])
  elif name.startswith('foot.'):local=rot(-12*rec*run-15*tuck+duck*[47,-24][k])
  elif name.startswith('upperarm01'):local=rot(run*(v*35+5)+tuck*[19,-51][k]+duck*[-57,15][k],0,-s*(29-12*duck))
  elif name.startswith('lowerarm01'):local=rot(run*(-25+v*11)-31*tuck+12*duck,0,s*3)
  rr.append(local if parent<0 else rr[parent]@local)
  t.append(h[i] if parent<0 else t[parent]+rr[parent]@(h[i]-h[parent]))
 coords=[]
 for p,w in zip(d['verts'],d['weights']):
  p=Vector(p);q=sum(((t[i]+rr[i]@(p-h[i]))*a for i,a in w if a>0),Vector((0,0,0)))
  coords.append((q.x,-q.z,q.y))
 low=min(p[2]for p in coords);coords=[(x,y,z-low)for x,y,z in coords]
 faces=[];mats=[]
 for i,tri in enumerate(d['tris']):
  for j in range(0,len(tri),3):faces.append(tuple(tri[j:j+3]));mats.append(i)
 mesh=bpy.data.meshes.new(f'Human {variant}');mesh.from_pydata(coords,[],faces);mesh.update()
 ob=bpy.data.objects.new(f'Human {variant}',mesh);scene.collection.objects.link(ob)
 for i,c in enumerate(d['colors']):mesh.materials.append(mat(str(i),c))
 for p,i in zip(mesh.polygons,mats):p.material_index=i;p.use_smooth=True
 scene.render.filepath=str(Path(f'human-output/Motion{pose}.jpg').resolve());bpy.ops.render.render(write_still=True)
 bpy.data.objects.remove(ob,do_unlink=True)

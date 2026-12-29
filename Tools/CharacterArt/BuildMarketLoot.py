"""Blender 4.3: generate the game pickup meshes, save compact indexed triangles, render previews."""
import bpy, math, gzip, struct
from math import pi,sin,cos
from pathlib import Path
from mathutils import Vector
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
output=Path('human-output');output.mkdir(exist_ok=True)
buf=bytearray(b'HRP1')
def put(fmt,*v):buf.extend(struct.pack('<'+fmt,*v))
def metal(name,h,m=.65,r=.31):
 rgb=tuple(x/255 for x in bytes.fromhex(h))
 mat=bpy.data.materials.new(name);mat.use_nodes=True
 p=mat.node_tree.nodes.get('Principled BSDF');p.inputs['Base Color'].default_value=(*(x**2.2 for x in rgb),1);p.inputs['Metallic'].default_value=m;p.inputs['Roughness'].default_value=r
 mat['rgb']=rgb;mat['m']=m;mat['r']=r
 return mat
gold=metal('Bright rim','FFCC57');bronze=metal('Aged gold','B96A17');light=metal('Relief','FFEA99');dark=metal('Oxidised','542D16',.3);red=metal('Red enamel','C71B19',.22);silver=metal('Nickel','E0E6EB',.78);teal=metal('Turquoise','0C6966',.18);leather=metal('Leather','824321',.04,.65);cord=metal('Cord','DEAB57',.1,.55)
def finish(m,b=0):
 o=bpy.context.object;o.data.materials.append(m)
 if b:
  mod=o.modifiers.new('Rounded edges','BEVEL');mod.width=b;mod.segments=2
 return o
def disc(x,y,z,r,d,m,b=0,n=48):
 bpy.ops.mesh.primitive_cylinder_add(vertices=n,radius=r,depth=d,location=(x,y,z),rotation=(pi/2,0,0));return finish(m,b)
def ring(x,y,z,r,d,m):
 bpy.ops.mesh.primitive_torus_add(major_segments=36,minor_segments=5,major_radius=r,minor_radius=d,location=(x,y,z),rotation=(pi/2,0,0));return finish(m)
def box(x,y,z,w,d,h,m,b=0,rot=0):
 bpy.ops.mesh.primitive_cube_add(size=1,location=(x,y,z),rotation=(0,rot,0));o=bpy.context.object;o.dimensions=(w,d,h);bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);return finish(m,b)
def tube(coords,r,m):
 c=bpy.data.curves.new('Cord','CURVE');c.dimensions='3D';c.bevel_depth=r;c.bevel_resolution=1;c.use_fill_caps=True
 s=c.splines.new('POLY');s.points.add(len(coords)-1)
 for p,v in zip(s.points,coords):p.co=(*v,1)
 o=bpy.data.objects.new('Braid',c);bpy.context.collection.objects.link(o);c.materials.append(m)
def stamp(txt,y,z,size,m):
 bpy.ops.object.text_add(location=(0,y,z),rotation=(pi/2,0,0));o=bpy.context.object;c=o.data;c.body=txt;c.align_x='CENTER';c.align_y='CENTER';c.size=size;c.extrude=.004;c.bevel_depth=.001;c.bevel_resolution=0;c.resolution_u=4
 c.font=bpy.data.fonts.load('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf');finish(m)
def save(k):
 bpy.context.view_layer.update();deps=bpy.context.evaluated_depsgraph_get();groups={};vs=[]
 for o in list(bpy.context.scene.objects):
  if o.type not in ('MESH','FONT','CURVE'):continue
  mat=o.data.materials[0];ids=groups.setdefault(mat,[]);ev=o.evaluated_get(deps);mesh=ev.to_mesh();mesh.calc_loop_triangles()
  tr=ev.matrix_world;normal=tr.to_3x3().inverted().transposed();lookup={}
  for tri in mesh.loop_triangles:
   for j in tri.loops:
    loop=mesh.loops[j];p=tr@mesh.vertices[loop.vertex_index].co;n=(normal@mesh.corner_normals[j].vector).normalized()
    # Convert world positions and hard edge normals together.
    # Y-up with front facing the camera. Reverse triangle order after reflection.
    val=(p.x,p.z,p.y,n.x,n.z,n.y)
    if val not in lookup:lookup[val]=len(vs);vs.append(val)
    ids.append(lookup[val])
   ids[-1],ids[-2]=ids[-2],ids[-1]
  ev.to_mesh_clear()
 assert len(vs)<65536
 put('ii',len(vs),len(groups))
 for v in vs:put('6f',*v)
 for m,ix in groups.items():
  put('5fi',*m['rgb'],m['m'],1-m['r'],len(ix));put(str(len(ix))+'H',*ix)
 print(k,len(vs),sum(len(f)//3 for f in groups.values()),len(groups))
 for o in list(bpy.context.scene.objects):
  if o.type in ('MESH','FONT','CURVE'):o.location.x+=(-1.35+.9*k);o.hide_viewport=True
# split each group into its own collection before the next export
def commit(k):
 save(k)
 for o in list(bpy.context.scene.objects):
  if o.hide_viewport:
   o.users_collection[0].objects.unlink(o);archive.append(o)
archive=[]
disc(0,0,0,.305,.052,bronze,.008,64)
for s in [-1]:
 ring(0,s*.026,0,.284,.017,gold);disc(0,s*.027,0,.257,.008,gold,.002)
 ring(0,s*.034,0,.219,.006,bronze)
 for j in range(32):
  a=j*pi/16
  disc(.242*sin(a),s*.034,.242*cos(a),.011,.009,light,0,6)
# Citadel gateway with crenellations and rising approach
box(0,-.039,.02,.254,.014,.105,bronze,.006)
for x in (-.11,.11):
 box(x,-.041,.034,.072,.020,.15,bronze,.005)
 for j in (-1,1):box(x+j*.024,-.042,.118,.023,.019,.027,bronze)
box(0,-.046,.008,.057,.014,.065,dark);disc(0,-.046,.04,.028,.014,dark,0,16)
for j in range(3):box(0,-.045,-.04-j*.017,.097+j*.031,.016,.011,light)
stamp('١',-.044,-.139,.145,bronze)
commit(0)
# Horseshoe magnet, silver pole pieces and brass collar
for x in [-.225,.225]:
 box(x,0,.091,.149,.143,.292,red,.015);box(x,0,.24,.155,.145,.038,gold,.004);box(x,0,.315,.15,.142,.118,silver,.009)
verts=[];faces=[]
for j in range(25):
 a=j*pi/24
 for radius,y in [(.15,-.071),(.30,-.071),(.30,.071),(.15,.071)]:verts.append((radius*cos(a),y,-.05-radius*sin(a)))
 if j:
  for i in range(4):
   p=4*(j-1)+i;q=4*(j-1)+(i+1)%4;faces.append((p,p+4,q+4,q))
mesh=bpy.data.meshes.new('Horseshoe');mesh.from_pydata(verts,[],faces);ob=bpy.data.objects.new('Magnet',mesh);bpy.context.collection.objects.link(ob);mesh.materials.append(red)
tube([(.227*cos(j*pi/24),-.074,-.05-.227*sin(j*pi/24)) for j in range(25)],.008,gold)
commit(1)
disc(0,0,0,.34,.09,gold,.015,8);disc(0,-.045,0,.305,.023,teal,.01,8)
for j in range(8):
 a=j*pi/4;disc(.276*cos(a),-.061,.276*sin(a),.018,.016,light,0,8)
stamp('×٢',-.066,0,.325,light)
commit(2)
# Drawstring purse with irregular pleats, loops, tails and gold seal
vs=[];faces=[]
for i,(z,r) in enumerate([(-.32,.035),(-.307,.188),(-.242,.265),(-.115,.297),(.001,.262),(.156,.123),(.19,.132),(.31,.20),(.29,.145),(.17,.015)]):
 for j in range(32):
  a=j*pi/16;w=r*(1+(.04 if i<4 else .135)*cos(8*a+.6*i));vs.append((w*sin(a),-.78*w*cos(a),z))
  if i:
   p=(i-1)*32+j;q=(i-1)*32+(j+1)%32;faces.append((p,q,q+32,p+32))
mesh=bpy.data.meshes.new('Purse');mesh.from_pydata(vs,[],faces);ob=bpy.data.objects.new('Pouch',mesh);bpy.context.collection.objects.link(ob);mesh.materials.append(leather)
for z in [.142,.171,.20]:tube([(.151*cos(j*pi/16),.132*sin(j*pi/16),z)for j in range(33)],.016,cord)
for s in [-1,1]:
 tube([(s*.10*(1-cos(j*pi/8)),-.142,.177+.059*sin(j*pi/8))for j in range(17)],.013,cord)
 tube([(0,-.14,.18),(s*.10,-.18,.075),(s*.15,-.20,.031)],.013,cord)
disc(0,-.226,-.093,.138,.049,bronze,.01);ring(0,-.253,-.093,.12,.011,gold);stamp('١٠',-.26,-.093,.167,light)
commit(3)
with gzip.open(output/'MarketLoot.bytes','wb') as f:f.write(buf)
for o in archive:bpy.context.scene.collection.objects.link(o);o.hide_viewport=False
scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=28;scene.cycles.use_denoising=False;scene.world.color=(.38,.36,.33)
scene.render.resolution_x=960;scene.render.resolution_y=272;scene.render.resolution_percentage=100
def aim(o):o.rotation_euler=(-o.location).to_track_quat('-Z','Y').to_euler()
for p in [(-2,-3,3),(3,-1,2)]:
 bpy.ops.object.light_add(type='AREA',location=p);l=bpy.context.object;l.data.energy=150;l.data.size=3;aim(l)
bpy.ops.object.camera_add(location=(.45,-6,1.3));cam=bpy.context.object;aim(cam);cam.data.type='ORTHO';cam.data.ortho_scale=3.63;scene.camera=cam
scene.render.filepath=str((output/'Preview.png').resolve());bpy.ops.render.render(write_still=True)

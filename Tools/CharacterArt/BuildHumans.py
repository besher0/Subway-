"""Generate compact skinned character assets from the CC0 MakeHuman base.
All clothing and poses are original prototype work; no actor likeness scans."""
import json, math, gzip, struct, os
from collections import defaultdict
from pathlib import Path
src=Path('mh-src')
v=[]; groups=defaultdict(list); g=''
for l in (src/'base.obj').read_text().splitlines():
 a=l.split()
 if not a:continue
 if a[0]=='v':v.append([float(x) for x in a[1:4]])
 elif a[0]=='g':g=a[1]
 elif a[0]=='f':groups[g].append([int(x.split('/')[0])-1 for x in a[1:]])
sk=json.loads((src/'default.mhskel').read_text())
raw_weights=json.loads((src/'default_weights.mhw').read_text())['weights']
bones=sk['bones']; selected={'root','spine05','spine03','spine01','neck03','head'}
for side in ('L','R'):
 for n in ('pelvis','clavicle','upperarm01','lowerarm01','wrist','upperleg01','lowerleg01','foot','toe1-1'):
  if n+'.'+side in bones:selected.add(n+'.'+side)
def ancestor(n):
 while n is not None and n not in selected:n=bones[n]['parent']
 return n
order=[]
while len(order)<len(selected):
 for n in sorted(selected):
  if n not in order and (ancestor(bones[n]['parent']) is None or ancestor(bones[n]['parent']) in order):order.append(n)
idx={n:i for i,n in enumerate(order)}
weights=defaultdict(lambda:defaultdict(float))
for n,pairs in raw_weights.items():
 i=idx[ancestor(n) or 'root']
 for vert,weight in pairs:weights[vert][i]+=weight
def avg(points):
 return [sum(p[i] for p in points)/len(points) for i in range(3)]
def norm(a):
 l=math.sqrt(sum(x*x for x in a));return [x/max(l,1e-8) for x in a]
def sub(a,b):return [a[i]-b[i] for i in range(3)]
def cross(a,b):return [a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0]]
def target(name):
 return [(int(a[0]),*[float(x) for x in a[1:4]]) for l in (src/(name+'.target')).read_text().splitlines() if (a:=l.split()) and len(a)==4 and a[0].isdigit()]
young=target('caucasian-male-young'); old=target('caucasian-male-old')
muscle=target('universal-male-young-maxmuscle-averageweight'); heavy=target('universal-male-old-averagemuscle-maxweight')
# matte linen, wool, leather, hair, skin, eyes, brass
palettes=[
 [(0.56,.36,.25),(.71,.64,.48),(.18,.24,.21),(.13,.15,.14),(.37,.13,.08),(.10,.075,.05),(.075,.052,.04),(.78,.76,.70),(.17,.11,.07),(.58,.42,.18)],
 [(.59,.37,.26),(.79,.73,.60),(.30,.16,.10),(.17,.15,.13),(.44,.19,.09),(.09,.065,.045),(.10,.075,.065),(.79,.76,.71),(.19,.13,.08),(.62,.44,.21)],
 [(.49,.31,.23),(.53,.57,.49),(.19,.22,.19),(.12,.13,.11),(.37,.29,.15),(.08,.063,.045),(.055,.042,.032),(.78,.76,.71),(.12,.09,.055),(.57,.42,.23)]]
for i,palette in enumerate(palettes):
 palette.extend([(.31,.145,.062),(.425,.215,.085)])
 palette[2]=[(.08,.245,.245),(.39,.115,.065),(.115,.155,.237)][i]
 palette[4]=[(.59,.094,.047),(.51,.095,.082),(.67,.383,.082)][i]
 palette[9]=(.87,.64,.274)
 if i==1:palette[6]=(.24,.205,.18)
 palette[3]=[(.105,.129,.15),(.16,.104,.082),(.095,.12,.17)][i]
base_ids=sorted({i for f in groups['body'] for i in f})
def build(variant):
 vv=[p.copy() for p in v]
 age=[.05,.72,.25][variant]; muscle_amt=[.28,.05,.43][variant];weight=[.05,.33,.07][variant]
 for a,fac in [(young,1-age),(old,age),(muscle,muscle_amt),(heavy,weight)]:
  for i,*d in a:
   for j in range(3):vv[i][j]+=d[j]*fac
 floor=min(vv[i][1] for i in base_ids); ceiling=max(vv[i][1] for i in base_ids)
 scale=[1.78,1.73,1.82][variant]/(ceiling-floor)
 center=sum(vv[i][2] for i in sk['joints'][bones['root']['head']])/len(sk['joints'][bones['root']['head']])
 coords=[[p[0]*scale,(p[1]-floor)*scale,(p[2]-center)*scale] for p in vv]
 heads=[avg([coords[i] for i in sk['joints'][bones[n]['head']]]) for n in order]
 # Determine skin/garment regions using body proportions and hand/wrist positions.
 h=ceiling-floor
 yr=lambda y:(y-floor)/h
 wrist=abs(vv[sk['joints'][bones['wrist.L']['head']][0]][0])
 xhand=wrist-.12
 def mat(p,ids=None):
  x,y,z=p; f=yr(y)
  if f>.862 or (abs(x)>xhand and f>.53):return 0
  if ids and sum(sum(weights[i].get(idx['wrist.'+s],0) for s in ('L','R')) for i in ids)/len(ids)>.40:return 0
  if f<.067:return 5
  if f<.563:return 3
  if f<.598 and abs(x)<1.9:return 4
  return 1 if abs(x)>1.65 else 2
 verts=[]; ws=[]; tris=[[] for _ in palettes[variant]];normals=defaultdict(lambda:[0,0,0])
 for f in groups['body']:
  n=cross(sub(coords[f[1]],coords[f[0]]),sub(coords[f[2]],coords[f[0]]))
  for i in f:
   for k in range(3):normals[i][k]+=n[k]
 def add(p,weight):
  i=len(verts);verts.append(p);ws.append(weight);return i
 def four(w):
  items=sorted(w.items(),key=lambda x:-x[1])[:4];total=sum(x[1] for x in items)
  if total<1e-8:items=[(idx['root'],1.)];total=1
  return [(i,w/total)for i,w in items]+[(0,0)]*(4-len(items))
 def polygons(faces,mi,lookup):
  for f in faces:
   m=mi(f);a=[lookup(i)for i in f]
   for j in range(1,len(a)-1):tris[m].extend([a[0],a[j],a[j+1]])
 ids={}
 for i in base_ids:
  p=coords[i].copy(); m=mat(vv[i],[i]);n=norm(normals[i])
  # Slight cloth thickness + subtle irregular folds, not a painted naked silhouette.
  if m!=0:
   amp=.002 if m==1 else .010
   if m==3:amp+=.008 + .010*math.sin(math.pi*max(0,min(1,(yr(vv[i][1])-.07)/.49)))
   amp+=.004*math.sin(55*p[1]+13*p[0])*math.sin(39*p[0]+p[1]*12)
   p=[p[k]+amp*n[k] for k in range(3)]
   if m==3 and abs(p[0])<.11 and .48<yr(vv[i][1])<.563 and p[2]>.03:p[2]=max(p[2],.145-.33*abs(p[0]))
  ids[i]=add(p,four(weights[i]))
 polygons([f for f in groups['body'] if yr(avg([vv[i]for i in f])[1])>.52 or abs(avg([vv[i]for i in f])[0])>3.5],lambda f:mat(avg([vv[i]for i in f]),f),lambda i:ids[i])
 # Scalp cap follows actual skull surface; short hairline and tapered sides.
 hairids={}
 heady=heads[idx['head']][1]
 def scalp(f):
  p=avg([coords[i]for i in f]);x,y,z=p
  return y>heady+(.055 if z<.09 else .110 if z>.17 else .082)+(.02 if variant==1 else 0)
 for f in groups['body']:
  if not scalp(f):continue
  for i in f:
   if i not in hairids:
    n=norm(normals[i]);p=coords[i];hairids[i]=add([p[k]+(.009 if variant==1 else .014)*n[k] for k in range(3)],four({idx['head']:1}))
  a=[hairids[i]for i in f]
  for j in range(1,len(a)-1):tris[6].extend([a[0],a[j],a[j+1]])
 # Actual helper eyeball mesh, iris at front-most part of sphere.
 for side,group in [('L','helper-l-eye'),('R','helper-r-eye')]:
  used=sorted({i for f in groups[group]for i in f});eye=avg([coords[i]for i in used]);fore=max(coords[i][2]for i in used)
  mp={i:add(coords[i],four({idx['head']:1})) for i in used}
  polygons(groups[group],lambda f:8 if avg([coords[i]for i in f])[2]>fore-.003 else 7,lambda i:mp[i])
 # Tailored layers. Each loop has a separate elliptical cross-section and follows the spine.
 from math import sin,cos,pi
 size=[1.78,1.73,1.82][variant]/1.78
 def jacket(y):
  levels=[(.96,'root'),(1.05,'spine05'),(1.23,'spine03'),(1.40,'spine01')]
  for (a,l),(b,r) in zip(levels,levels[1:]):
   if y<=b:
    u=max(0,(y-a)/(b-a));return four({idx[l]:1-u,idx[r]:u})
  return four({idx['spine01']:1})
 def shell(rows,mi,hat=False,tilt=0,flute=0):
  prev=[];count=48
  for y,xr,zr,z in rows:
   ring=[]
   for j in range(count):
    u=2*pi*j/count;w=1+flute*sin(12*u+2*y)
    x=xr*sin(u)*w;yy=(heady+y if hat else y*size)+x*tilt
    ring.append(add([x,yy,z+zr*cos(u)*w],four({idx['head']:1}) if hat else jacket(y)))
   if prev:
    for j in range(count):
     k=(j+1)%count;tris[mi].extend([prev[j],prev[k],ring[k],prev[j],ring[k],ring[j]])
   prev=ring
 def orb(x,y,z,rx,ry,rz,mi,bone):
  rings=[]
  for a in range(9):
   t=pi*(a/8-.5);ring=[]
   for j in range(16):
    u=2*pi*j/16
    ring.append(add([x+rx*cos(t)*sin(u),y+ry*sin(t),z+rz*cos(t)*cos(u)],four({idx[bone]:1}) if bone else jacket(y/size)))
   if rings:
    for j in range(16):
     k=(j+1)%16;tris[mi].extend([rings[j],rings[k],ring[k],rings[j],ring[k],ring[j]])
   rings=ring
 # Coat, woven waist wrap and gold braid
 shell([(.936,.217,.177,.083),(1.04,.205,.157,.097),(1.15,.188,.148,.096),(1.29,.217,.166,.094),(1.405,.232,.155,.084),(1.475,.195,.122,.079),(1.52,.083,.086,.084)],2,flute=.018)
 for y in [.981,1.006,1.031,1.056,1.081]:
  r=.239-(y-.98)*.38
  shell([(y-.018,r-.007,r-.061,.084),(y,r,r-.05,.084),(y+.016,r-.006,r-.061,.084)],4,tilt=.075,flute=.008)
  if y<1 or y>1.07:shell([(y-.004,r+.001,r-.049,.084),(y+.004,r+.001,r-.049,.084)],9,tilt=.075)
 for y,z in [(1.135,.245),(1.19,.252),(1.25,.260),(1.31,.261),(1.37,.250),(1.428,.235)]:
  for side in (-1,1):orb(side*.026,y*size,z,.009,.009,.008,9,None)
 # Folded scarf worn at neck
 for j in range(3):
  r=.14-j*.012
  shell([(1.464+.025*j,r*.86,r*.88,.087),(1.49+.025*j,r,r,.087),(1.514+.025*j,r*.82,r*.84,.087)],1 if variant!=2 else 4,tilt=.15*(-1)**j,flute=.028)
 # Fez and wound headcloth, with different silhouettes
 hat=4 if variant!=2 else 2
 shell([(.077,.098,.119,.113),(.094,.109,.13,.113),(.172,.092,.109,.113),(.185,.080,.098,.113),(.187,.001,.001,.113)],hat,True,.06)
 if variant==1:
  orb(0,heady+.19,.11,.015,.01,.015,6,'head')
  orb(-.091,heady+.114,.065,.012,.065,.014,6,'head')
 else:
  for j in range(4):
   y=.074+j*.018;r=.115+.007*sin(j)
   shell([(y-.014,r-.012,r+.006,.11),(y,r,r+.018,.11),(y+.017,r-.012,r+.006,.11)],1 if variant==0 else 3,True,(-1)**j*.13,.012)
   shell([(y-.003,r+.001,r+.019,.11),(y+.001,r+.001,r+.019,.11)],4 if variant==0 else 9,True,(-1)**j*.13)
 

 # Sewn layers, using a local moving frame along the limbs.
 def loft(rows,material,n=24,fold=.0):
  last=[]
  for i,(center,rx,rz,influence) in enumerate(rows):
   axis=norm(sub(rows[min(i+1,len(rows)-1)][0],rows[max(0,i-1)][0]))
   ref=[0,0,1] if abs(axis[2])<.95 else [1,0,0]
   u=norm(cross(axis,ref));v=cross(u,axis)
   ring=[]
   for j in range(n):
    a=2*pi*j/n;r=1+fold*cos(7*a+.45*i)
    ring.append(add([center[k]+r*(rx*u[k]*sin(a)+rz*v[k]*cos(a))for k in range(3)],influence))
   if last:
    for j in range(n):
     k=(j+1)%n;tris[material].extend([last[j],last[k],ring[k],last[j],ring[k],ring[j]])
   last=ring
 def point(a,b,u):return [x*(1-u)+y*u for x,y in zip(a,b)]
 def limb(a,b,t,rx,rz,w):
  return (point(heads[idx[a]],heads[idx[b]],t),rx,rz,four({idx[a]:1-w,idx[b]:w}))
 def line(points,r,mi):
  loft([(p,r,r,jacket(p[1]/size))for p in points],mi,8)
 def rounded(x,y,z,rx,ry,rz,mi,bone):
  rows=[]
  for t,r in [(-1,.03),(-.98,.86),(-.88,1),(.88,1),(.98,.86),(1,.03)]:
   rows.append(([x,(y+t*ry)*size,z],rx*r,rz*r,four({idx[bone]:1})))
  loft(rows,mi,24)
 for side in ['.L','.R']:
  sg=1 if side=='.L' else -1
  ua,la,wr,hip,knee,foot=[n+side for n in ('upperarm01','lowerarm01','wrist','upperleg01','lowerleg01','foot')]
  # Gathered cotton sleeves and turned cuffs
  sleeve=[limb(ua,la,t,a,a*.98,w) for t,a,w in [(-.16,.050,0),(.04,.087,0),(.29,.094,0),(.62,.088,.04),(.92,.081,.32)]]
  sleeve.extend([limb(la,wr,t,a,a,w) for t,a,w in [(.09,.084,0),(.28,.088,0),(.49,.073,0),(.63,.078,0),(.70,.056,0),(.76,.051,0)]])
  loft(sleeve,1,24,.055)
  for t in [.69,.77]:
   loft([limb(la,wr,t+q,r,r,0)for q,r in [(-.05,.053),(-.04,.068),(.032,.067),(.05,.033)]],1,24)
  # Loose pleated trousers gathered into leather boots
  leg=[limb(knee,foot,t,a,b,w)for t,a,b,w in [(.77,.052,.059,.15),(.72,.071,.07,.07),(.66,.079,.084,0),(.61,.104,.11,0),(.50,.098,.118,0),(.29,.126,.135,0),(.06,.124,.139,0)]]
  leg.extend([limb(hip,knee,t,a,b,w)for t,a,b,w in [(.93,.131,.148,.35),(.71,.146,.165,.04),(.45,.159,.174,0),(.28,.16,.17,0),(.03,.149,.153,0),(-.15,.095,.105,0)]])
  loft(leg,3,32,.048)
  loft([limb(knee,foot,t,r,r*1.10,w) for t,r,w in [(1.07,.058,1),(.98,.074,.8),(.83,.069,.18),(.77,.081,.08),(.71,.083,.05),(.69,.070,.05)]],5)
  loft([limb(knee,foot,t,r,r*1.10,.10)for t,r in [(.765,.080),(.76,.086),(.724,.086),(.72,.079)]],10)
  fx,fy,fz=heads[idx[foot]]
  rounded(fx,.049,fz+.072,.079,.045,.165,5,foot)
  rounded(fx,.014,fz+.073,.081,.014,.168,6,foot)
  # Trim the facing, two lines of gold piping
  for dx in [.0,.012]:
   line([[sg*(x+dx),y*size,z] for x,y,z in [(.051,1.08,.246),(.057,1.18,.244),(.065,1.28,.256),(.076,1.36,.246),(.106,1.45,.214),(.124,1.485,.158)]],.0035,9)
 # Distinct leather shoulder straps and folded flap bag, visible in the chase view
 for sg in ([1,-1] if variant==2 else [1 if variant==0 else -1]):
  route=[(-.128,1.486,.105),(-.144,1.49,.045),(-.152,1.454,-.018),(-.132,1.41,-.060),(-.080,1.34,-.078),(-.018,1.26,-.086),(.058,1.166,-.072),(.132,1.07,-.064)]
  pts=[[sg*x,y*size,z] for x,y,z in route]
  loft([(p,.034,.013,jacket(p[1]/size))for p in pts],10,12)
  for edge in (-1,1):
   line([[x+edge*.019,y,z-.011] for x,y,z in pts[2:]],.0022,9)
  if variant!=2:
   x=.103*sg
   rounded(x,1.04,-.106,.151,.117,.069,10,'spine05')
   rounded(x,1.084,-.151,.15,.077,.037,11,'spine05')
   rounded(x,1.022,-.19,.022,.066,.01,5,'spine05')
   rounded(x,1.022,-.201,.018,.017,.007,9,'spine05')
 if variant==2:
  rounded(0,1.268,-.093,.040,.04,.019,9,'spine03')

 # Irises with pupils, shaped brows and individually fitted facial hair.
 for side in (-1,1):
  x=side*.030;z=[.210,.202,.211][variant];y=heady+[.040,.038,.040][variant]
  orb(x,y,z,.006,.006,.0028,8,'head')
  orb(x,y,z+.002,.0034,.0034,.0015,6,'head')
  orb(x+.0015,y+.002,z+.0034,.0009,.0009,.0007,7,'head')
  loft([([side*xx,heady+yy,z+zz],r,r*.75,four({idx['head']:1}))for xx,yy,zz,r in [(.010,.053,.006,.003),(.023,.055,.006,.005),(.037,.058,.002,.004),(.049,.056,-.004,.003),(.056,.051,-.01,.001)]],6,10)
  if variant:
   loft([([side*xx,heady+yy,z+zz],r,r*.87,four({idx['head']:1}))for xx,yy,zz,r in [(.001,-.026,.018,.006),(.013,-.025,.017,.009),(.025,-.027,.013,.008),(.036,-.032,.008,.006),(.044,-.038,.002,.002)]],6,12)
 if variant==1:
  # Select the outer jaw by depth and align the salt-and-pepper beard with its contour.
  beard={}
  for f in groups['body']:
   x,y,z=avg([coords[i]for i in f]);dy=y-heady
   if -.098<dy<min(.023,-.053+abs(x)*.60) and z>.134 and (dy<-.054 or abs(x)>.036):
    for i in f:
     if i not in beard:
      n=norm(normals[i]);beard[i]=add([coords[i][k]+(.007+.002*sin(coords[i][0]*340))*n[k] for k in range(3)],four({idx['head']:1}))
    a=[beard[i]for i in f]
    for j in range(1,len(a)-1):tris[6].extend([a[0],a[j],a[j+1]])

 # Build little-endian compressed data with explicit schema. All lengths checked by runtime.
 out=bytearray(b'HRG1')
 def pack(fmt,*args):out.extend(struct.pack('<'+fmt,*args))
 pack('i',len(order))
 for n,p in zip(order,heads):
  b=n.encode();pack('B',len(b));out.extend(b);pack('i3f',idx.get(ancestor(bones[n]['parent']),-1),*p)
 pack('i',len(verts))
 for p,w in zip(verts,ws):pack('3f4B4f',*p,*[i for i,x in w],*[x for i,x in w])
 pack('i',len(tris))
 for c,t in zip(palettes[variant],tris):
  pack('3fi',*c,len(t))
  pack(str(len(t))+'H',*t)
 assert len(verts)<65536
 name='Runner'+str(variant)
 with gzip.open('human-output/'+name+'.bytes','wb',compresslevel=9) as f:f.write(out)
 # Preview data for Blender; Unity has the same vertices, bone bind pose and materials.
 Path('human-output/'+name+'.json').write_text(json.dumps({'verts':verts,'tris':tris,'colors':palettes[variant],'weights':ws,'bones':order,'heads':heads,'parents':[idx.get(ancestor(bones[n]['parent']),-1)for n in order]}))
 print(name,len(verts),sum(len(t)//3 for t in tris),'triangles',len(order),'bones',len(out),'bytes uncompressed',os.stat('human-output/'+name+'.bytes').st_size,'compressed')
for i in range(3):build(i)

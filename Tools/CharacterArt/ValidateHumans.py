import gzip,struct,math
from pathlib import Path
from collections import deque
for p in sorted(Path('human-output').glob('Runner*.bytes')):
 b=gzip.decompress(p.read_bytes()); off=0
 def rd(fmt):
  global off
  x=struct.unpack_from('<'+fmt,b,off);off+=struct.calcsize('<'+fmt);return x
 assert b[:4]==b'HRG1';off=4;nb,=rd('i');assert nb==24
 for i in range(nb):
  n,=rd('B');name=b[off:off+n].decode();off+=n;par,*xyz=rd('i3f');assert -1<=par<i and all(math.isfinite(x)for x in xyz)
 nv,=rd('i');assert nv<65000
 for i in range(nv):
  *xyz,a,c,d,e,w,x,y,z=rd('3f4B4f');assert all(math.isfinite(f)for f in xyz) and max(a,c,d,e)<nb and abs(w+x+y+z-1)<1e-5
 nsub,=rd('i');tri=0
 for i in range(nsub):
  *color,n=rd('3fi');assert n%3==0;ids=rd(str(n)+'H');assert not ids or max(ids)<nv;tri+=n//3
 assert off==len(b)
 print(p.name,'PASS',nb,'bones',nv,'vertices',tri,'triangles')
for fps in (30,60,120):
 q=deque();a=0;z=0;dt=1/fps;maxlen=0
 for frame in range(150*fps):
  z+=dt*min(20,8+frame*dt*.12);q.append(z);target=z-4
  while q and q[0]<=target:a=q.popleft()
  if target>=0:assert a<=target<=q[0]
  maxlen=max(maxlen,len(q))
 assert maxlen<=fps//2+1 and z>1920
 print(fps,'fps trail bounded',maxlen,'samples, distance',round(z))
b=gzip.decompress(Path('human-output/MarketLoot.bytes').read_bytes());off=4;assert b[:4]==b'HRP1'
for name in ['Citadel','Magnet','Multiplier','Purse']:
 n,g=rd('ii');assert 0<n<65536 and 0<g<=12
 v=[rd('6f') for i in range(n)]
 assert all(math.isfinite(x)and abs(x)<1.001 for p in v for x in p)
 for i in range(g):
  *c,k=rd('5fi');assert 0<k<=180000 and k%3==0
  assert max(rd(str(k)+'H'))<n
 print(name,n,'vertices',g,'finishes OK')
assert off==len(b)

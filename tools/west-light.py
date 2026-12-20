"""Bake cosine sky visibility and local contact with Embree; never run in the player."""
from pathlib import Path
import struct, time
import numpy as np
from embreex import rtcore_scene
from embreex.mesh_construction import TriangleMesh
from scipy.ndimage import gaussian_filter

work=Path('D:/data/geoscene/derived/westlight')
now=time.monotonic()
def log(*x):
 print(round(time.monotonic()-now,2),*x,flush=True)
scene=rtcore_scene.EmbreeScene()
meshes=[];surfaces=[]
with (work/'world.bin').open('rb') as f:
 while h:=f.read(12):
  kind,n,ni=struct.unpack('<iii',h)
  v=np.fromfile(f,'<f4',6*n).reshape(n,6)
  t=np.fromfile(f,'<i4',ni).reshape(-1,3)
  p=v[:,:3].copy()
  if kind in (20,21):
   t=t[::3] if kind==21 else t
  if kind==14:t=t[p[t,1].max(1)>.08]
  meshes.append(TriangleMesh(scene,p,np.ascontiguousarray(t)))
  if kind in (5,8,12,13,14):surfaces.append(v)
log('geometry',len(meshes),sum(map(len,surfaces)))
def sky(rays):
 k=np.arange(rays,dtype='f')
 radius=np.sqrt((k+.5)/rays)
 return np.stack((np.sin(2.399963*k)*radius,np.sqrt(1-radius**2),np.cos(2.399963*k)*radius),axis=-1)
def dist(p,d):
 return np.minimum(500,scene.run(np.ascontiguousarray(p,dtype='f'),np.ascontiguousarray(d,dtype='f'),query='DISTANCE'))
def surface(v):
 p,n=np.split(v,2,axis=1)
 p=np.ascontiguousarray(p+n*.022)
 u=np.cross(n,np.where(abs(n[:,1:2])>.94,np.array([1,0,0],'f'),np.array([0,1,0],'f')))
 u/=np.maximum(.0001,np.linalg.norm(u,axis=1,keepdims=True))
 b=np.cross(n,u);total=np.zeros(len(p),'f');contact=total.copy()
 for x,y,z in sky(24):
  d=dist(p,n*y+u*x+b*z)
  total+=1/(1+d*.011)
  contact+=1/(1+d*2.75)
 # Store occlusion instead of visibility: missing mesh channels mean unoccluded.
 return np.stack((total,contact),axis=-1)/24
with (work/'vertex.bin').open('wb') as f:
 for v in surfaces:
  for j in range(0,len(v),100000):
   surface(v[j:j+100000]).astype('<f4').tofile(f)
log('vertices done')
w,h=1024,2048
z,x=np.mgrid[0:h,0:w].astype('f')
x=(x+.5)*.075-28;z=(z+.5)*.075-76.8
p=np.stack((x,np.where(abs(x)>11.7,.154,.049),z),axis=-1).astype('f').reshape(-1,3)
ao=np.zeros((len(p),2),'f')
for i,v in enumerate(sky(32)):
 d=dist(p,np.broadcast_to(v,p.shape))
 ao[:,0]+=1/(1+d*.012)
 ao[:,1]+=1/(1+d*1.94)
 if i%8==7:log('sky rays',i+1)
ao=ao.reshape(h,w,2)/32
ao[:,:,0]=gaussian_filter(ao[:,:,0],2.8)
ao[:,:,1]=gaussian_filter(ao[:,:,1],.66)
np.clip(ao*255,0,255).astype('u1').tofile(work/'floor.bin')
log('floor',ao.mean(axis=(0,1)))


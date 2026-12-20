from pathlib import Path
import numpy as np,DracoPy as dc,json,struct,sys,math
root=Path('D:/data/geoscene/raw/shinjuku')
out=Path('unity/Assets/survey/data')
out.mkdir(parents=True,exist_ok=True)
lat,lon=map(math.radians,(35.68915,139.6923))
c,s=np.cos,np.sin
r=6378137/np.sqrt(1-.00669437999*s(lat)**2)
origin=np.array([r*c(lat)*c(lon),r*c(lat)*s(lon),r*(1-.00669437999)*s(lat)])
east=np.array([-s(lon),c(lon),0]); up=np.array([c(lat)*c(lon),c(lat)*s(lon),s(lat)])
north=np.cross(up,east)
a=math.radians(15.4)
basis=np.array([c(a)*east+s(a)*north,up,-s(a)*east+c(a)*north]).T
records=[]
near=0;count=0
for key in json.loads((root/'west.json').read_text()):
 f=(root/f'data{key}.b3dm').read_bytes()
 v,lenb,ft,fb,bt,bb=struct.unpack_from('<6I',f,4)
 gl=28+ft+fb+bt+bb
 ln=struct.unpack_from('<I',f,gl+12)[0]
 g=json.loads(f[gl+20:gl+20+ln])
 buf=f[gl+28+ln:]
 offset=g['extensions']['CESIUM_RTC']['center']-origin
 def raw(idx):
  b=g['bufferViews'][idx];i=b.get('byteOffset',0)
  return buf[i:i+b['byteLength']]
 if g.get("images"):(root/f'{key}.webp').write_bytes(raw(g['images'][0]['bufferView']))
 total=[]
 for p in g['meshes'][0]['primitives']:
  ext=p['extensions']['KHR_draco_mesh_compression'];m=dc.decode(raw(ext['bufferView']))
  def attr(k): return m.get_attribute_by_unique_id(ext['attributes'][k])['data']
  def rot(v):return v[:,[0,2,1]]*[1,-1,1]
  pos=(rot(m.points)+offset)@basis
  norm=rot(m.normals)@basis
  idx=attr('_BATCHID').flatten()
  uv=np.zeros((len(pos),2));uv[:,0]=-1
  if 'TEXCOORD_0' in ext['attributes']:uv=attr('TEXCOORD_0')*[1,-1]+[0,1]
  verts=np.column_stack((pos,norm,uv,idx))[m.faces.flatten()]
  total.append(verts)
 t=np.vstack(total); buildings=[]
 for j in np.unique(t[:,8]):
  q=t[t[:,8]==j]
  lo=q[:,:3].min(0);hi=q[:,:3].max(0)
  if np.linalg.norm((lo+hi)[[0,2]]*.5)>505:continue
  # Custom bridge structures and plantings replace the simplified ground proxies.
  if key in (648,650) and (hi[1]-lo[1]<19 or key==648 and j==12 or key==650 and j==2):continue
  q[:,0]-=8.6; q[:,2]-=52
  count+=1
  near+=int(np.linalg.norm((lo+hi)[[0,2]]*.5)<225)
  q[:,1]-=lo[1]+.12
  buildings.append(q)
 if buildings:
  rec=np.vstack(buildings)
  print(key,len(buildings),len(rec)//3)
  records.append((key,rec))
with (out/'west.bin').open('wb') as w:
 w.write(struct.pack('<ii',len(records),count))
 for key,q in records:
  v,idx=np.unique(q[:,:8].astype('<f4'),axis=0,return_inverse=True)
  w.write(struct.pack('<iii',key,len(v),len(idx)))
  w.write(v.tobytes());w.write(idx.astype('<i4').tobytes())
print('buildings',count,near,'triangles',sum(len(q)//3 for k,q in records))

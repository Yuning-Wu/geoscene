"""Poly Haven CC0 glTF conversion for street furniture. Local game assets only."""
from pathlib import Path
import numpy as np,json,requests,hashlib,struct
out=Path("unity/Assets/survey/street")
def fetch(item):
 data=requests.get(item["url"],timeout=75).content
 if hashlib.md5(data).hexdigest()!=item['md5']:raise ValueError(item['url'])
 return data
def info(key):
 cache=Path('D:/data/geoscene/cache/tmp/ph-'+key+'.json')
 if cache.exists():return json.loads(cache.read_text())
 return requests.get("https://api.polyhaven.com/files/"+key,headers={'User-Agent':'WestScene/2.0 (local model conversion)'},timeout=25).json()
def pack(key,short):
 asset=info(key)['gltf']['1k']['gltf']
 g=json.loads(fetch(asset));incs=asset['include']
 buf=fetch(incs[g['buffers'][0]['uri']])
 def acc(idx):
  a=g['accessors'][idx];b=g['bufferViews'][a['bufferView']]
  assert not b.get('byteStride')
  d=np.dtype({5126:'<f4',5125:'<u4',5123:'<u2',5121:'u1'}[a['componentType']])
  return np.frombuffer(buf,d,count=b['byteLength']//d.itemsize,offset=b.get('byteOffset',0)+a.get('byteOffset',0)).reshape(a['count'],-1)
 verts=[];indices=[];n=0
 for node in g['nodes']:
  assert 'matrix' not in node and 'children' not in node
  xyz=np.array(node.get('rotation',[0,0,0,1]));w=xyz[-1];xyz=xyz[:3]
  def rot(p):return p+2*np.cross(xyz,np.cross(xyz,p)+w*p)
  for q in g['meshes'][node['mesh']]['primitives']:
   a=q['attributes']
   p=rot(acc(a['POSITION'])*node.get('scale',[1,1,1]))+node.get('translation',[0,0,0])
   normal=rot(acc(a['NORMAL']))
   uv=acc(a['TEXCOORD_0'])*[1,-1]+[0,1]
   verts.append(np.column_stack((p,normal,uv)))
   indices.append(acc(q['indices']).astype('i4')+n)
   n+=len(p)
 allv=np.vstack(verts);p=allv[:,:3];p-=p.min(axis=0);p-=p.max(axis=0)*[.5,0,.5]
 print(short,'bounds',np.ptp(p,axis=0),'verts',len(p),flush=True)
 idx=np.vstack(indices)
 with (out/(short+'.bin')).open('wb') as f:
  f.write(struct.pack('<ii',n,idx.size));f.write(allv.astype('<f4').tobytes());f.write(idx.astype('<i4').tobytes())
 for filename,item in incs.items():
  if '_diff_' in filename:(out/(short+'.jpg')).write_bytes(fetch(item))
for name,short in [('utility_box_01','service'),('utility_box_02','switchgear'),('concrete_road_barrier_02','barricade')]:
 pack(name,short)
(out/'resurfaced.jpg').write_bytes(fetch(info('worn_asphalt')['Diffuse']['2k']['jpg']))

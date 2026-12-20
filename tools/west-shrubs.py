"""Poly Haven CC0. Pack local glTF shrub variants with their glTF transforms."""
from pathlib import Path
import numpy as np, requests, hashlib, json, struct
base=Path('unity/Assets/survey/street')
j=requests.get('https://api.polyhaven.com/files/shrub_02',headers={'User-Agent':'ShinjukuScene/1.0 (local asset evaluation)'},timeout=25).json()
def get(item):
 b=requests.get(item['url'],timeout=60).content
 assert hashlib.md5(b).hexdigest()==item['md5']
 return b
asset=j['gltf']['1k']['gltf']
g=json.loads(get(asset))
buf=get(asset['include']['shrub_02.bin'])
(base/'shrub.jpg').write_bytes(get(asset['include']['textures/shrub_02_diff_1k.jpg']))
(base/'shrub-mask.jpg').write_bytes(get(j['Alpha']['1k']['jpg']))
def acc(i):
 a=g['accessors'][i];b=g['bufferViews'][a['bufferView']]
 assert not b.get('byteStride')
 return np.frombuffer(buf,dtype={5123:'<u2',5125:'<u4',5126:'<f4'}[a['componentType']],count=a['count']*{'VEC3':3,'VEC2':2,'SCALAR':1}[a['type']],offset=a.get('byteOffset',0)+b.get('byteOffset',0)).reshape(a['count'],-1)
with (base/'shrubs.bin').open('wb') as f:
 for n in g['nodes'][:4]:
  q=g['meshes'][n['mesh']]['primitives'][0];a=q['attributes']
  p=acc(a['POSITION']);u=acc(a['TEXCOORD_0']);v=acc(a['NORMAL'])
  xyz=np.array(n['rotation'][:3]);w=n['rotation'][3]
  def rot(p):return p+2*np.cross(xyz,np.cross(xyz,p)+w*p)
  p=rot(p);p-=p.min(axis=0);p-=p.max(axis=0)*[.5,0,.5]
  idx=acc(q['indices'])
  print(p.max(axis=0),len(idx))
  f.write(struct.pack('<ii',len(p),len(idx)))
  f.write(np.column_stack((p,rot(v),u*[1,-1]+[0,1])).astype('<f4').tobytes())
  f.write(idx.astype('<i4').tobytes())

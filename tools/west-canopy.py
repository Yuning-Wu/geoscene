"""Pack Poly Haven Tree Small 02 glTF (CC0). QGIS Python 3.12 + isolated westlight dependencies."""
import json,hashlib,requests,shutil,struct
from pathlib import Path
import numpy as np, scipy.sparse as sp, fast_simplification as fs
from scipy.spatial import cKDTree
raw=Path('D:/data/geoscene/raw/tree_small_02');raw.mkdir(exist_ok=True)
out=Path("unity/Assets/survey/street")
if not (raw/'tree.bin').exists():
 meta=requests.get('https://api.polyhaven.com/files/tree_small_02',headers={'User-Agent':'ShinjukuScene/1.0 (local model conversion)'},timeout=30).json()
 item=meta['gltf']['1k']['gltf']
 def get(f,b):
  data=requests.get(b['url'],timeout=150).content
  assert hashlib.md5(data).hexdigest()==b['md5']
  (raw/f).write_bytes(data)
 get('tree.gltf',item)
 get('mask.jpg',meta['leaves_alpha']['1k']['jpg'])
 for f,b in item['include'].items():
  if 'diff' in f:get(Path(f).name,b)
 get('tree.bin',item['include']['tree_small_02.bin'])
g=json.loads((raw/'tree.gltf').read_text())
def acc(i):
 a=g['accessors'][i];b=g['bufferViews'][a['bufferView']]
 dt=np.dtype({5126:'<f4',5125:'<u4',5123:'<u2'}[a['componentType']])
 return np.fromfile(raw/'tree.bin',dt,count=b['byteLength']//dt.itemsize,offset=b.get('byteOffset',0)).reshape(a['count'],-1)
with (out/'canopy.bin').open('wb') as f:
 for i in (0,5,10):
  p,n,u,t=acc(i),acc(i+1),acc(i+2),acc(i+4).reshape(-1,3)
  if i==5:
   edges=sp.coo_matrix((np.ones(len(t)*3),(t.ravel(),t[:,[1,2,0]].ravel())),shape=(len(p),len(p)))
   count,ids=sp.csgraph.connected_components(edges,directed=False)
   sizes=np.bincount(ids)
   mid=np.column_stack([np.bincount(ids,weights=v)/sizes for v in p.T])
   rand=np.random.default_rng(124)
   keep=rand.random(count)<np.where(sizes>40,.089,.176)
   ix,t=np.unique(t[keep[ids[t[:,0]]]],return_inverse=True)
   center=mid[ids[ix]]
   p=center+(p[ix]-center)*np.where(sizes[ids[ix]]>40,2.07,1.58)[:,None]
  else:
   verts,t=fs.simplify(p,t.astype(np.int32),target_count=16500 if i==0 else 4900,agg=7)
   ix=cKDTree(p).query(verts)[1];p=verts
  print(i,len(p),t.size//3)
  f.write(struct.pack('<ii',len(p),t.size))
  f.write(np.column_stack((p,n[ix],u[ix]*[1,-1]+[0,1])).astype('<f4').tobytes())
  f.write(t.astype('<i4').tobytes())
for s,d in zip(['tree_small_02_branch_diff_1k','tree_small_02_leaves_diff_1k','tree_small_02_diff_1k','mask'],['limb','leaf','trunk','leaf-alpha']):
 shutil.copyfile(raw/(s+'.jpg'),out/(d+'.jpg'))

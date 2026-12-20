import requests,hashlib,json,concurrent.futures
from pathlib import Path
base=Path('unity/Assets/survey/street')
base.mkdir(exist_ok=True)
def fetch(key):
 req=requests.get('https://api.polyhaven.com/files/'+key,headers={'User-Agent':'ShinjukuScene/1.0 (local asset evaluation)'},timeout=25)
 r=req.json()
 if 'puresky' in key: target=[('hdri','2k','hdr','clouds.hdr')]
 else:target=[('Diffuse','2k','jpg',key+'.jpg'),('nor_gl','2k','jpg',key+'-n.jpg'),('Rough','2k','jpg',key+'-r.jpg')]
 for cat,size,ext,file in target:
  if file.endswith('.hdr') and (base/file).exists():continue
  if cat not in r:print(key,cat,r.keys());continue
  item=r[cat][size][ext];f=base/file
  if not f.exists() or hashlib.md5(f.read_bytes()).hexdigest()!=item['md5']:
   data=requests.get(item['url'],timeout=75).content
   assert hashlib.md5(data).hexdigest()==item['md5'],item['url']
   f.write_bytes(data)
  print(file,f.stat().st_size,flush=True)
with concurrent.futures.ThreadPoolExecutor(4) as pool:list(pool.map(fetch,['concrete_debris','rebar_reinforced_concrete','concrete_tile_facade','cracked_concrete']))

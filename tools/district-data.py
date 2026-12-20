from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
import requests,json,math,time,re
root=Path('D:/data/geoscene/raw/shinjuku')
base=re.search(r'\((https://assets.cms[^ ]+)/tileset.json\)',Path('tools/shinjuku-sources.md').read_text(encoding='utf8')).group(1)
jobs=[];keys=[]
def visit(t):
 if not t.get('children') and 'content' in t:
  a,b,c,d,*_=t['content']['boundingVolume']['region']
  ds=math.hypot(max(0,math.degrees(a)-139.70149,139.70149-math.degrees(c))*90480,max(0,math.degrees(b)-35.69356,35.69356-math.degrees(d))*110950)
  if ds<650:
   uri=t['content']['uri'];keys.append(int(uri[9:-5]))
   jobs.append((base+'/'+uri,root/Path(uri).name))
 for k in t.get('children',[]):visit(k)
visit(json.loads((root/'tileset.json').read_text())['root'])
(root/'extent.json').write_text(json.dumps(keys))
(root/'gsi').mkdir(exist_ok=True)
for z,side in [(18,14),(15,6)]:
 n=2**z;x0=round((139.70149/360+.5)*n);y0=round((1-math.asinh(math.tan(math.radians(35.69356)))/math.pi)*n/2)
 print(z,x0,y0,flush=True)
 for i in range(-side//2,side//2):
  for j in range(-side//2,side//2):
   x=x0+i;y=y0+j
   jobs.append((f'https://cyberjapandata.gsi.go.jp/xyz/seamlessphoto/{z}/{x}/{y}.jpg',root/'gsi'/f'{z}_{i}_{j}.jpg'))
def get(job):
 url,p=job
 if p.exists():return
 for a in range(3):
  try:
   r=requests.get(url,timeout=20);r.raise_for_status()
   assert r.content.startswith((b'b3dm',b'\xff\xd8'))
   p.write_bytes(r.content);time.sleep(.15);return
  except Exception as e:
   if a==2:print(p,e,flush=True)
   time.sleep(1+a)
with ThreadPoolExecutor(5) as pool:list(pool.map(get,jobs))
print('complete',sum(p.exists() for u,p in jobs),len(jobs))

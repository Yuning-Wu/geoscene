import json,math
from pathlib import Path
data=json.loads(Path('D:/data/geoscene/raw/shinjuku/osm.json').read_text(encoding='utf-8'))['elements']
def local(v):
 x=(v['lon']-139.70149)*90480;y=(v['lat']-35.69356)*110950
 a=math.radians(15.4)
 return [-math.sin(a)*x-math.cos(a)*y,math.cos(a)*x-math.sin(a)*y]
pos={v['id']:local(v) for v in data if v['type']=='node'}
out=[]
for v in data:
 t=v.get('tags',{});h=t.get('highway')
 if v['type']!='way' or not h or h not in ('tertiary','primary','secondary','trunk','unclassified','residential','service','pedestrian','living_street') or 'tunnel' in t:continue
 points=[pos[k] for k in v['nodes']]
 width=max(4,float(t.get('lanes','2').split(';')[0])*3 if t.get('lanes','2').isnumeric() else 5)
 if h=='service':width=3
 for a,b in zip(points,points[1:]):
  if abs(a[0])<170 and abs(a[1]-30)<200:out.append(' '.join('%.3f'%k for k in a+b+[width]))
Path('unity/Assets/duel/resources/streets.txt').write_text('\n'.join(out))
print(len(out))

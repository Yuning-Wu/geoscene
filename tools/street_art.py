from PIL import Image,ImageDraw,ImageFont
import numpy as np,math,json,random,wave
from pathlib import Path
out=Path('unity/Assets/duel/resources')
src=Path('D:/data/geoscene/raw/shinjuku')
for f in src.glob('*.webp'):
 im=Image.open(f).convert('RGB')
 im.thumbnail((4096 if f.stem in ('618','617') else 2048,)*2)
 im.save(out/('tile'+f.stem+'.jpg'),quality=91)
rng=random.Random(82)
jp='C:/Windows/Fonts/YuGothB.ttc'
eng='C:/Windows/Fonts/impact.ttf'
def text(d,xy,txt,size,cl,font=jp,stroke=0):
 d.text(xy,txt,font=ImageFont.truetype(font,size),anchor='mm',fill=cl,stroke_width=stroke)
a=Image.new('RGB',(2048,2048),'#080d23')
pairs=[('091342','29f4fc'),('df1042','fff1b0'),('ffbb21','201533'),('143dce','f8fcff'),('112046','ff2674'),('6b0dd4','fcb6f7'),('edffff','0040be'),('088471','e5ffdc')]
labels=['新宿東口','電脳百貨店','カラオケ','夜行特急','歌舞伎町','珈琲喫茶','東京書房','焼肉横丁','光速通信','とんかつ','一番街','中央通り','音楽市場','映画劇場','牛丼定食','薬と化粧品','未来電器','ラーメン','両替所','南風ビール','青空銀行','星のホテル','駐車場','回転寿司']
for i,label in enumerate(labels):
 im=Image.new('RGB',(512,256),'#'+pairs[i%8][0]);d=ImageDraw.Draw(im);cl='#'+pairs[i%8][1]
 if i%2==0:d.rectangle((10,10,501,245),outline=cl,width=4)
 text(d,(256,111),label,min(134,460//len(label)),cl,stroke=2)
 text(d,(256,207),['S H I N J U K U    /    2 4 H','TOKYO     +     NIGHT','OPEN   10:00 - 03:00','K A B U K I C H O'][i%4],29,cl,eng)
 a.paste(im,(i%4*512,i//4*256))
for i,label in enumerate(['居酒屋','免税店','漫画喫茶','東京電気','焼鳥','麺処','日本料理','深夜営業','ゲーム','時計店','串揚げ','歌舞伎町','楽器','映画館','新宿','酒場']):
 im=Image.new('RGB',(128,512),'#'+pairs[(i+1)%8][0]);d=ImageDraw.Draw(im);cl='#'+pairs[(i+1)%8][1]
 d.rectangle((5,6,122,505),outline=cl,width=3)
 for j,c in enumerate(label):text(d,(64,256+(j-(len(label)-1)/2)*110),c,97,cl,stroke=1)
 a.paste(im,(128*i,1536))
a.save(out/'type.png')
a=Image.new('RGB',(2048,1024))
for i in range(4):
 im=Image.new('RGB',(1024,512));d=ImageDraw.Draw(im)
 bg,hi,sun=[((19,12,68),(253,29,137),'#ffae36'),((8,9,45),(0,172,247),'#7dfffe'),((176,21,65),(251,135,31),'#ffdf75'),((49,12,101),(228,41,239),'#fcfacc')][i]
 for y in range(512):d.line((0,y,1024,y),fill=tuple(int(b+(h-b)*(y/512)**.8) for b,h in zip(bg,hi)))
 for k in range(155):
  x=rng.randrange(1024);y=rng.randrange(330);d.rectangle((x,y,x+2,y+2),fill='white')
 d.ellipse((500,45,900,445),fill=sun)
 for j in range(3):
  for x in range(0,1024,3):
   h=int(math.sin(x*.017+2*j)*26+math.cos(x*.052)*8)+j*57+292
   if j==2:h-=rng.randint(0,12)*5 if (x//33)%3 else 0
   d.line((x,h,x,512),width=3,fill=[(65,40,116),(22,20,75),(9,11,45)][j])
 for k in range(14):
  x=rng.randrange(1024);y=rng.randrange(310,470);d.line((x,y,x+100,y-3),fill=sun,width=rng.randint(1,5))
 text(d,(268,192),['夜 明','未来','極楽','星空'][i],166,'white',stroke=3)
 text(d,(254,337),['MIDNIGHT  FM','AFTER  RAIN','UTOPIA','NEON  SKY'][i],67,'white',eng)
 for y in range(0,512,5):d.line((0,y,1024,y),fill=bg)
 a.paste(im,((i%2)*1024,i//2*512))
a.save(out/'posters.jpg',quality=95)


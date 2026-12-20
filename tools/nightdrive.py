import numpy as np,wave
from pathlib import Path
R=32000; beat=60/132; rng=np.random.default_rng(339); out=Path("unity/Assets/duel/resources")
def save(name,x):
 x=np.int16(31500*np.tanh(x))
 with wave.open(str(out/(name+".wav")),'w') as w:
  w.setnchannels(x.ndim);w.setsampwidth(2);w.setframerate(R);w.writeframes(x.astype('<i2').tobytes())
def tone(m):return 440*2**((m-69)/12)
def at(d):return np.arange(int(d*R))/R
sin=lambda u:np.sin(2*np.pi*u)
def saw(u):return u%1*2-1
N=round(128*beat*R)
mix=np.zeros((N,2))
def add(start,v,g=.5,pan=0):
 i=int(start*beat*R)%N;s=v[:,None]*np.array([1-pan,1+pan])*.72*g
 j=min(len(v),N-i);mix[i:i+j]+=s[:j];mix[:len(s)-j]+=s[j:]
def noise(t):return rng.standard_normal(len(t))
def hp(t):
 n=noise(t);return n-np.roll(n,1)
for bar in range(32):
 base=bar*4
 root,ch=[(38,[53,57,60,64]),(34,[53,58,62,65]),(41,[53,57,60,67]),(36,[55,60,64,67])][bar%4]
 for q in range(4):
  t=at(.45);add(base+q,(sin(48*t-1.46*np.exp(-93*t))*np.exp(-9*t)+.16*hp(t)*np.exp(-200*t)),1.23)
  if q%2:
   t=at(.22);add(base+q,(.4*noise(t)+.28*hp(t)+.34*sin(185*t))*np.exp(-18*t),.78)
  for a in [.25,.5,.75]:
   t=at(.123);add(base+q+a,hp(t)*np.exp((-35 if a==.5 else -89)*t),.19 if a==.5 else .08,.26 if a==.25 else -.23)
  for a in [.5,.75]:
   t=at(beat*.24);f=tone(root-(12 if a==.5 else 0));add(base+q+a,(sin(f*t)+.4*sin(2*f*t)+.29*saw(f*t))*np.sin(t/t[-1]*np.pi)**.6,.58)
  t=at(.44);env=np.minimum(1,t*12)*np.minimum(1,(t[-1]-t)*15)
  for j,m in enumerate(ch):
   f=tone(m);add(base+q+.08,env*(.52*saw(f*t)+.42*saw(f*1.004*t)+.5*sin(f*t)),.125,(j-1.5)*.32)
 melody=[[69,72,76,77,76,72,69,67],[65,69,72,74,72,70,69,65],[69,72,76,79,81,79,76,72],[67,64,67,72,76,74,72,67]][bar%4]
 for j,m in enumerate(melody):
  if bar%8 in (0,1) and j%2:continue
  t=at(.40); f=tone(m+(12 if bar%8>=4 and j in [2,5] else 0))
  v=(sin(t*f)+.26*sin(t*f*2.004)+.3*saw(t*f*.998))*np.exp(-8*t)*np.minimum(t*140,1)*np.minimum(1,(t[-1]-t)*60)
  for k in range(3):add(base+j*.5+.75*k,v,.37*.35**k,(-1)**k*.32)
 if bar%4==3:
  t=at(1.4);add(base+.85,(hp(t)*.06+sin(190*t+150*t*t)*.09)*(t/1.4)**2)
save('nightdrive',mix*.82)
for i in range(9):
 t=at([.47,.59,1.2,.32,.18,1.8,.37,.8,.11][i]);f=[680,220,139,380,134,108,540,58,920][i]
 x=t/t[-1];pitch=f*t*(1-x*.48) if i not in (0,5,8) else f*t*(.35+x*.46)
 v=(sin(pitch)+.35*sin(2.03*pitch)+noise(t)*[.16,.55,.33,.48,.8,.21,.35,.4,.025][i])*np.exp(-4*x)*np.minimum(1,300*t)
 save('fx'+str(i),v*.7)
# A short loop of stereo rainfall and a damp footfall, generated without samples.
t=at(12)
def showers():
 r=noise(t); wet=(r+.54*np.roll(r,1)+.23*np.roll(r,2))*.05
 for _ in range(590):
  i=int(rng.integers(len(t)-2400));a=np.arange(2300)/R
  wet[i:i+len(a)]+=sin(a*rng.uniform(820,2600)*(1+a*4))*np.exp(-120*a)*rng.uniform(.005,.066)
 return wet
save('rain',np.column_stack([showers(),showers()]))
t=at(.23);save('step',(.64*sin(t*88*(1-t*1.3))+.27*noise(t))*np.exp(-t*30)+.075*noise(t)*np.exp(-((t-.055)/.046)**2))


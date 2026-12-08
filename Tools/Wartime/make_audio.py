"""Original synthesized mechanical/environmental cues, 44.1 kHz mono. No speech."""
from pathlib import Path
import numpy as np
from scipy.signal import butter,sosfilt
from scipy.io.wavfile import write
out=Path('Assets/Audio/Resources/Wartime');out.mkdir(parents=True,exist_ok=True)
sr=44100;rng=np.random.default_rng(1942)
def save(name,a):
 a=np.tanh(a);a=a/max(1,np.max(np.abs(a))/.88);write(out/(name+'.wav'),sr,(a*32767).astype(np.int16))
def noise(n,cut):return sosfilt(butter(2,cut,fs=sr,output='sos'),rng.normal(0,1,n))
t=np.arange(sr*23)/sr;f=420+140*np.sin(2*np.pi*t/8-.8);phase=np.cumsum(f)/sr*2*np.pi
s=(np.sin(phase)*.55+np.sin(phase*1.012)*.22+np.sin(phase*2)*.14)*np.minimum(t/2,1)*np.minimum((23-t)/4,1)
save('siren',s)
t=np.arange(int(sr*3.5))/sr;a=noise(len(t),7000)*np.exp(-t*26)*2+noise(len(t),240)*np.exp(-t*1.8)*1.3
for delay,gain in [(.21,.32),(.48,.21),(.87,.12)]:
 n=int(delay*sr);a[n:]+=a[:-n].copy()*gain
save('strike',a*np.minimum(t/.001,1)*np.minimum((3.5-t)/.25,1))
t=np.arange(int(sr*.55))/sr
save('gun',noise(len(t),9000)*np.exp(-t*55)*2+np.sin(t*2*np.pi*90)*np.exp(-t*16)*.6+noise(len(t),700)*np.exp(-t*7)*.3)
t=np.arange(sr*4)/sr;a=noise(len(t),280)*np.exp(-t*2)*2+noise(len(t),6000)*np.exp(-t*4)*.7
for d,g in [(.45,.4),(.8,.25),(1.2,.15)]:n=int(d*sr);a[n:]+=a[:-n].copy()*g
save('mine',a*np.minimum((4-t)/.4,1))

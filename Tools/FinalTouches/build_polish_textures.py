"""Original repeatable paint/paper assets; no downloaded artwork is shipped."""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
out=Path(__file__).resolve().parents[2]/'Assets/WatchDemo/Resources/FinalTouches'
out.mkdir(parents=True,exist_ok=True)
rng=np.random.default_rng(152)
def noise(size,coarse):
 a=Image.fromarray(rng.integers(0,256,(coarse,coarse),dtype=np.uint8)).resize((size,size),Image.Resampling.BICUBIC)
 return np.asarray(a).astype(float)/255
n=noise(1024,32)*.65+noise(1024,256)*.35
for name,base in [('PumpEnamel',(190,137,55)),('PumpBrass',(176,146,86)),('PumpRubber',(154,53,36)),('TelegramTray',(94,111,111))]:
 grain=rng.normal(0,2,(1024,1024,1));a=np.array(base)[None,None,:]*(.86+.20*n[:,:,None])+grain
 if name=='PumpEnamel':
  chips=noise(1024,180)<.18;a[chips]=np.array([83,78,63]);salt=noise(1024,14)>.79;a[salt]=a[salt]*.8+np.array([218,204,163])*.2
 if name=='PumpBrass':a+=np.sin(np.arange(1024)[:,None,None]*.8)*2
 if name=='PumpRubber':a*=.88+.12*(np.sin(np.arange(1024)[None,:,None]*.27)>.5)
 Image.fromarray(np.uint8(np.clip(a,0,255))).save(out/(name+'.png'))
# A small roughness-normal surface breaks up the cast enamel under actual lights.
h=noise(1024,180);dy,dx=np.gradient(h);normal=np.dstack((-dx*.22,-dy*.22,np.ones_like(h)));normal/=np.linalg.norm(normal,axis=2)[:,:,None]
Image.fromarray(np.uint8((normal*.5+.5)*255)).save(out/'PumpEnamelNormal.png')
fontbase=Path('/System/Library/Fonts')
serif='/System/Library/Fonts/Supplemental/Times New Roman Bold.ttf'
mono='/System/Library/Fonts/Supplemental/Courier New.ttf'
sans='/System/Library/Fonts/Supplemental/Arial Bold.ttf'
def F(path,size):return ImageFont.truetype(path,size)
def paper(w,h):
 a=rng.normal(0,1.3,(h,w,1))+np.array([225,215,183])[None,None,:]
 yy,xx=np.mgrid[0:h,0:w];edge=np.minimum.reduce([xx/w,(w-1-xx)/w,yy/h,(h-1-yy)/h]);a-=np.exp(-edge[:,:,None]*70)*14
 return Image.fromarray(np.uint8(np.clip(a,0,255)))
im=paper(2048,1280);d=ImageDraw.Draw(im);ink=(48,56,51);red=(132,53,43)
d.rectangle((32,34,2016,1245),outline=ink,width=5)
d.line((32,290,2016,290),fill=ink,width=5)
d.line((390,34,390,290),fill=ink,width=4);d.line((1650,34,1650,290),fill=ink,width=4)
d.text((1020,120),'SALTWATER HARBOR',font=F(serif,84),fill=ink,anchor='mm')
d.text((1020,225),'TELEGRAM',font=F(serif,94),fill=ink,anchor='mm')
d.text((210,100),'NAVAL',font=F(sans,49),fill=ink,anchor='mm');d.text((210,165),'PRIORITY',font=F(sans,45),fill=ink,anchor='mm');d.text((210,235),'SERVICE 1942',font=F(mono,29),fill=ink,anchor='mm')
d.text((1830,108),'RECEIVED',font=F(sans,45),fill=red,anchor='mm');d.text((1830,185),'NIGHT WATCH',font=F(mono,32),fill=ink,anchor='mm');d.text((1830,246),'FORM S.H. 14',font=F(mono,27),fill=ink,anchor='mm')
d.text((100,339),'TO: KETTLE ROCK LIGHT',font=F(mono,48),fill=ink)
d.text((100,416),'FOR: DUTY MACHINIST',font=F(mono,48),fill=ink)
d.line((75,505,1970,505),fill=ink,width=3)
d.text((100,555),'RELAY THESE BUTTONS IN ORDER',font=F(sans,50),fill=ink)
d.text((100,1145),'SEND TO THE KEEPER ON FLOOR 4  -  STOP',font=F(mono,39),fill=ink)
# Faint old folds stay below the ink; no extra lore or decorative handwriting.
d.line((1018,510,1021,1100),fill=(204,194,163),width=2)
im.save(out/'TelegramPaper.png')
g=paper(512,1024);d=ImageDraw.Draw(g)
d.rectangle((12,12,499,1011),outline=ink,width=10)
d.text((256,83),'WATER',font=F(sans,69),fill=ink,anchor='mm')
d.text((256,154),'DANGER',font=F(sans,48),fill=(145,34,27),anchor='mm')
d.rectangle((57,195,456,220),fill=(164,45,31))
for y in range(243,827,58):d.line((72,y,140,y),fill=ink,width=6)
d.line((72,234,72,830),fill=ink,width=5)
d.rectangle((57,672,456,694),fill=(45,103,65));d.text((305,744),'SAFE',font=F(sans,56),fill=(27,79,49),anchor='mm')
d.text((256,900),'PUMP TO',font=F(sans,45),fill=ink,anchor='mm');d.text((256,958),'GREEN',font=F(sans,49),fill=(27,79,49),anchor='mm')
g.save(out/'PumpGauge.png')
print('Wrote pump enamel/brass/rubber textures, cast normal map, telegram stock and printed water gauge.')

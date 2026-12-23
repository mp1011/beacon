import sys,subprocess,io
from PIL import Image
S=sys.argv[1]; PATH='src/Content/hero.pixels.png'
# reference only: run from the repo root as 'python walk.py <folder for previews>'; rewrites the walk row of PATH
# always starts from the untouched art in commit f16624d, so reruns do not stack
src=Image.open(io.BytesIO(subprocess.check_output(['git','show','f16624d:'+PATH]))).convert('RGBA')
F=[src.crop((i*32,48,i*32+32,96)) for i in range(4)]
P=sorted({F[k].getpixel((x,y))[:3] for k in range(4) for x in range(32) for y in range(48) if F[k].getpixel((x,y))[3]},key=sum)
C=dict(zip('abcdefghijklmnopqrstuvwxyz',P)); T=(0,0,0,0)
def put(f,x,y,c): f.putpixel((x,y),C[c]+(255,))
K=F[1].copy()
# grey smudges on the keyframe's shirt and chin
for x,y,c in [(17,33,'t'),(19,33,'t'),(14,35,'t'),(15,35,'v'),(16,35,'v'),(12,32,'e'),(19,30,'i'),(22,24,'s')]: put(K,x,y,c)
def left(y,arm):   # first keyframe column owned by the rigid body on row y
    if y<=22: return 0
    if y<=28: return {23:10,24:12,25:14}.get(y,13)
    return 10 if arm else 15
KN={24:26,25:26,26:25,27:24,28:23,29:22,30:21,31:21,32:20,33:20}  # knife + hand start column
body=[(0,1),(0,0),(0,0),(0,1)]; knife=[1,0,1,0]
out=[]
for k in range(4):
    g=F[k].copy(); dx,dy=body[k]
    if k==1: out.append(K.copy()); continue
    arm=(k==3)
    for y in range(0,36+dy):
        for x in range(32):
            ky=y-dy
            if ky<0 or x>=left(ky,arm): g.putpixel((x,y),T)
    for ky in range(36):
        for x in range(left(ky,arm),32):
            p=K.getpixel((x,ky))
            if not p[3]: continue
            st=KN.get(ky,99)
            if knife[k] and x>st: continue      # moved below; column st stays to bridge the gap
            g.putpixel((x,ky+dy),p)
    if knife[k]:
        for ky,st in KN.items():
            for x in range(st,31):
                p=K.getpixel((x,ky))
                if p[3]: g.putpixel((x+1,ky+dy),p)
    if k==2:  # arm swinging in front of the body
        for y,a,b in [(30,14,17),(31,14,17),(32,14,17),(33,15,19),(34,15,19)]:
            for x in range(a,b+1): g.putpixel((x,y),F[2].getpixel((x,y)))
        put(g,13,35,'v')
    if k==0:
        for x in (11,12,13): put(g,x,29,'g')   # grey smudge on the cape
    out.append(g)
im=Image.open(PATH).convert('RGBA')
for k,g in enumerate(out): im.paste(g,(k*32,48))
im.save(PATH)
def big(f,s): 
    b=Image.new('RGBA',f.size,(90,90,110,255)); b.alpha_composite(f); return b.resize((f.width*s,f.height*s),0)
sh=Image.new('RGBA',(1300,980))
for i in range(4): sh.paste(big(F[i],10),(i*325,0)); sh.paste(big(out[i],10),(i*325,490))
sh.save(S+'/walk_compare.png')
fr=[]
for i in range(4):
    c=Image.new('RGBA',(520,384)); c.paste(big(F[i],8),(0,0)); c.paste(big(out[i],8),(264,0)); fr.append(c.convert('RGB'))
fr[0].save(S+'/walk_compare.gif',save_all=True,append_images=fr[1:],duration=167,loop=0)
n=lambda A:[sum(A[i].getpixel((x,y))!=A[(i+1)%4].getpixel((x,y)) for x in range(32) for y in range(48)) for i in range(4)]
print('changed px between frames before',n(F),'after',n(out))
o=Image.open(PATH); print(o.size,o.mode,'pixels changed outside walk row:',sum(o.getpixel((x,y))!=src.getpixel((x,y)) for x in range(128) for y in list(range(48))+list(range(96,192))))

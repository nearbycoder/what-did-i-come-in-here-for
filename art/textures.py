"""Tileable packed detail textures: R albedo multiplier (0.5 = neutral), GB normal, A gloss multiplier.
Run: uv run --with numpy --with pillow python art/textures.py"""
import numpy as np, os
from PIL import Image
N=512
OUT=os.path.join(os.path.dirname(__file__),'../game/Assets/Resources/Tex')
rng=np.random.default_rng(7)
yy,xx=np.mgrid[0:N,0:N]/N
def noise(fx,fy=None,oct=4,seed=0):
    fy=fy or fx; r=np.random.default_rng(seed); out=np.zeros((N,N)); amp=1; tot=0
    for o in range(oct):
        gx,gy=int(fx*2**o),int(fy*2**o); g=r.random((gy,gx))
        x=xx*gx; y=yy*gy; x0=x.astype(int); y0=y.astype(int); u=x-x0; v=y-y0; u=u*u*(3-2*u); v=v*v*(3-2*v)
        a=g[y0%gy,x0%gx]; b=g[y0%gy,(x0+1)%gx]; c=g[(y0+1)%gy,x0%gx]; d=g[(y0+1)%gy,(x0+1)%gx]
        out+=amp*((a*(1-u)+b*u)*(1-v)+(c*(1-u)+d*u)*v); tot+=amp; amp*=.5
    return out/tot
def save(name,alb,h,gloss=None,k=6):
    dx=(np.roll(h,-1,1)-np.roll(h,1,1))*k; dy=(np.roll(h,-1,0)-np.roll(h,1,0))*k
    n=1/np.sqrt(dx*dx+dy*dy+1); gx=-dx*n*.5+.5; gy=dy*n*.5+.5   # image v runs down, uv v runs up
    g=np.full((N,N),.5) if gloss is None else gloss
    im=np.stack([alb,gx,gy,g],-1).clip(0,1)*255
    Image.fromarray(im.astype('uint8'),'RGBA').save(f'{OUT}/{name}.png'); print(name)
def smooth(a,b,x): t=((x-a)/(b-a)).clip(0,1); return t*t*(3-2*t)
def edge(cx,cy,wx,wy,soft):  # 1 inside cell, 0 on grout, for fractional coords
    ex=np.minimum(cx,1-cx); ey=np.minimum(cy,1-cy); return smooth(wx,wx+soft,ex)*smooth(wy,wy+soft,ey)
def cells(nx,ny,offset=0,seed=1):
    y=yy*ny; r=y.astype(int); x=xx*nx+offset*(r%2); c=np.floor(x).astype(int)%nx
    v=np.random.default_rng(seed).random((ny,nx))[r%ny,c]; return x%1,y%1,v

g=noise(3,48,4,1); warp=noise(3,3,3,2); grain=.5+.5*np.sin((yy*26+warp*5+g*1.2)*2*np.pi)
save('wood',.40+.13*grain*.7+.1*g,grain*.25+g*.5,.42+.16*g,4)
cx,cy,v=cells(2,8,.5,3); e=edge(cx,cy,.004,.02,.02); g2=noise(4,64,4,5); gr=.5+.5*np.sin((yy*40+noise(2,8,3,8)*4+v*9)*2*np.pi)
save('planks',(.36+.2*v+.08*gr+.06*g2)*(.45+.55*e),e*.9+g2*.18,(.4+.2*g2)*e+.1*(1-e),7)
cx,cy,v=cells(4,4,0,4); e=edge(cx,cy,.02,.02,.03); save('tile',(.47+.06*v)*(.72+.28*e),e+noise(8,8,2,3)*.04,.2+.45*e,8)
cx,cy,v=cells(8,16,.5,5); e=edge(cx,cy,.02,.04,.05); nz=noise(32,32,3,6); save('brick',(.38+.2*v+.08*nz)*(.7+.3*e),e+nz*.35,.35+.15*nz,7)
cx,cy,v=cells(5,5,.5,6); w=noise(6,6,3,12); e=edge((cx+.08*(w-.5))%1,(cy+.08*(w-.5))%1,.03,.03,.08); save('stone',(.36+.18*v+.12*noise(24,24,3,9))*(.55+.45*e),e*1.2+w*.6,.4*e+.1,7)
s=noise(4,256,2,10)*.6+noise(2,128,2,11)*.4; save('metal',.46+.08*s,s*.25,.4+.2*s,3)
n1=noise(6,6,5,13); save('concrete',.42+.16*n1,noise(64,64,3,14)*.4+n1*.4,.4+.2*n1,4)
n2=noise(48,48,3,15); save('plaster',.47+.05*noise(5,5,4,16),n2*.5,.5*np.ones((N,N)),2.5)
wx=np.abs(np.sin(xx*64*np.pi)); wy=np.abs(np.sin(yy*64*np.pi)); ck=((xx*64).astype(int)+(yy*64).astype(int))%2
save('fabric',.42+.12*np.where(ck,wx,wy)+.03*noise(8,8,3,17),np.where(ck,wx,wy)*.5,.3*np.ones((N,N)),4)
c=noise(128,128,2,18); save('carpet',.38+.24*c,c,.15*np.ones((N,N)),4)
save('paper',.47+.05*noise(16,16,4,19),noise(90,90,2,20)*.2,.4*np.ones((N,N)),2)
i1=np.abs(noise(5,5,4,21)-.5)*2; cr=1-smooth(0,.06,i1); save('ice',.45+.12*noise(4,4,4,22)+.18*cr,noise(6,6,3,23)*.8-cr*.3,.55+.1*i1,4)
save('snow',.48+.04*noise(8,8,4,24),noise(20,20,4,25)*.9,.3+.3*(noise(200,200,1,26)>.93),5)
l=noise(40,40,3,27); save('leather',.42+.14*l,smooth(.3,.6,l)*.5,.4+.2*l,4)
# riveted plate, 1 plate per tile
e=edge(xx,yy,.012,.012,.012); riv=np.zeros((N,N))
for a in np.arange(.0625,1,.125):
    for (px,py) in((a,.05),(a,.95),(.05,a),(.95,a)):
        d=np.hypot(xx-px,yy-py); riv=np.maximum(riv,1-smooth(.010,.020,d))
r=noise(5,5,5,28); save('plate',(.4+.16*r)*(.6+.4*e)+.04*riv,e*.8+riv*.7+r*.15,.35+.25*r,6)
# --- two-colour patterns: R 0..1 is the mask, used with _Pattern=1
def pat(name,m,h=None,k=2): save(name,m,m*.2 if h is None else h,.5*np.ones((N,N)),k)
pat('checker',(((xx*4).astype(int)+(yy*4).astype(int))%2)*1.,edge(xx*4%1,yy*4%1,.01,.01,.02),5)
pat('stripes',smooth(.47,.53,np.abs((xx*6)%1-.5)*2))
pat('gingham',((((xx*12)%1)<.5)*.5+(((yy*12)%1)<.5)*.5))
cx=(xx*6)%1;row=(yy*6).astype(int);cx=(xx*6+.5*(row%2))%1; pat('dots',smooth(.2,.23,np.hypot(cx-.5,(yy*6)%1-.5)))
# 70s circles
u=(xx*3)%1-.5; vv=(yy*3)%1-.5; d=np.maximum(np.abs(u),np.abs(vv)*1.); rr=np.hypot(u,vv); q=np.hypot(np.abs(u)-.5,np.abs(vv)-.5)
# drawn at four times the size and shrunk: hard rings go jagged up close
def big(s): M=N*s; Y,X=np.mgrid[0:M,0:M]/M; u=(X*3)%1-.5; v=(Y*3)%1-.5; r=np.hypot(u,v); q=np.hypot(np.abs(u)-.5,np.abs(v)-.5); m=np.where(r<.47,(np.sin(r*2*np.pi*4.6)>-.1)*1.,(q>.14)*.75); return m
N=1024; m70=big(4).reshape(N,4,N,4).mean((1,3)); pat('seventies',m70); N=512
# damask: mirrored blobs
u=np.abs(((xx*3)%1)-.5)*2; vv=(yy*2)%1; row=((xx*3).astype(int))%2; 
def bl(cx,cy,rx,ry,p=2): return (np.abs((u-cx)/rx)**p+np.abs((vv-cy)/ry)**p)<1
m=bl(0,.5,.20,.16)|bl(.34,.62,.20,.07)|bl(.30,.38,.16,.06)|bl(0,.78,.10,.12)|bl(0,.22,.13,.10)|bl(.55,.70,.09,.05)|bl(.5,.30,.08,.05)|bl(1,.0,.24,.13)|bl(1,1,.24,.13)|bl(.8,.12,.10,.05)|bl(.8,.88,.10,.05)
m&=~(bl(0,.5,.09,.08)|bl(0,.78,.04,.06)|bl(1,0,.1,.06)|bl(1,1,.1,.06)); from PIL import ImageFilter
mm=np.array(Image.fromarray((np.tile(m,(3,3))*255).astype('uint8')).filter(ImageFilter.GaussianBlur(2)))[N:2*N,N:2*N]/255.
pat('damask',1-mm,mm*.4,3)
h=np.abs(((xx*8)%1)-.5)+0; z=((yy*8+h*1.0)%1); pat('zigzag',smooth(.45,.5,np.abs(z-.5)*2))
# blobs like scattered thoughts / terrazzo
r=np.random.default_rng(40); t=np.ones((N,N))
for k in range(120):
    px,py,rad=r.random(),r.random(),.01+.03*r.random(); a=r.random()*3.14; s=.4+.6*r.random()
    dx=(xx-px+.5)%1-.5; dy=(yy-py+.5)%1-.5; X=dx*np.cos(a)+dy*np.sin(a); Y=(-dx*np.sin(a)+dy*np.cos(a))/s
    t=np.minimum(t,np.where(np.hypot(X,Y)<rad,.15+.5*r.random(),1))
pat('terrazzo',t)

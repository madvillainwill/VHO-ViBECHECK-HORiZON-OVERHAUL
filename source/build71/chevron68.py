"""Build 68 map chevron: the drift radar's outline and two tones, one thin even dark edge, smooth edges.
The game shrinks this picture with no smaller copies in the file, so the edge ramp is as wide as one drawn pixel."""
import math
BODY=[(18,1.4),(34.7,24.3),(29.5,28.7),(18,12.9),(6.5,28.7),(1.3,24.3)]
EDGE=1.25; EA=.8; SHADE=.72; K=.76/36; OX=.12; OY=.5-14.9*K
SEG=[(BODY[i],BODY[(i+1)%6]) for i in range(6)]
def sd(x,y):
    d=1e9;ins=False
    for (ax,ay),(bx,by) in SEG:
        ex=bx-ax;ey=by-ay;wx=x-ax;wy=y-ay
        h=min(1,max(0,(wx*ex+wy*ey)/(ex*ex+ey*ey)));d=min(d,(wx-ex*h)**2+(wy-ey*h)**2)
        if (ay>y)!=(by>y) and wx<wy*ex/ey:ins=not ins
    d=math.sqrt(d);return -d if ins else d
def ramp(v):
    t=min(1,max(0,.5-v));return t
def pixel(u,v,w):
    """Premultiplied (light, alpha), u and v in 0..1 of the cell; w = ramp width in outline units."""
    x=(u-OX)/K;y=(v-OY)/K;d=sd(x,y);b=ramp(d/w);o=ramp((d-EDGE)/w)
    return b*(1-(1-SHADE)*ramp((18-x)/w)), b+EA*(o-b)
def draw(n,w):
    return [[pixel((i+.5)/n,(j+.5)/n,w) for i in range(n)] for j in range(n)]

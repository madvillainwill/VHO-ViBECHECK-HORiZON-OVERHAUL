"""Build 69 map chevron, "4A": build 68's outline with rounded corners, a sharp color edge and a tight dark edge that fades out fast."""
from chevron68 import sd,ramp,K,OX,OY,SHADE
W=1.4; ROUND=1.0; ZOOM=1.05; REACH=2.8; DARK=.8
CX=(.5-OX)/K; CY=(.5-OY)/K
def pixel(u,v,w=W):
    """Premultiplied (light, alpha), u and v in 0..1 of the cell; the cell center stays the turning point."""
    x=(u-.5)/K*ZOOM+CX; y=(v-.5)/K*ZOOM+CY; d=sd(x,y)-ROUND; b=ramp(d/w)
    q=min(1,max(0,1-d/REACH)); a=b+(1-b)*DARK*q*q*(3-2*q)
    return b*(1-(1-SHADE)*ramp((18-x)/w)), a
def draw(n,w=W):
    return [[pixel((i+.5)/n,(j+.5)/n,w) for i in range(n)] for j in range(n)]

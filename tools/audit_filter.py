# tools/audit_filter.py < audit list: drops joins that are meant to touch (doors and windows set into walls, trim behind furniture, scenery outside)
import re,sys
for l in sys.stdin:
    m=re.search(r'OVERLAP ([\d.]+)cm n=(\d+)  (.*?) \(.*? x (.*?) \(',l)
    if m:
        d,n,a,b=float(m[1]),int(m[2]),m[3],m[4]; names=a+' '+b
        if a.startswith('[shell') or b.startswith('[shell'):
            if re.search(r'\b(door|window|tannoy)',names) and d<8: continue
            if d<3.6: continue
        if 'hill' in names or ('rug' in names and d<2): continue
        if d<1: continue
    if 'THROUGH' in l and re.search('tannoy|bench',l) and float(re.search(r'([\d.]+)cm',l)[1])<6: continue
    print(l.rstrip()[6:])

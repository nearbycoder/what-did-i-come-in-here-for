"""Contact sheet: python tools/sheet.py out.jpg cols width files..."""
import sys; from PIL import Image
o,c,w=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]); f=sys.argv[4:]; h=w*9//16; im=Image.new('RGB',(c*w,((len(f)+c-1)//c)*h))
for i,p in enumerate(f): im.paste(Image.open(p).resize((w,h),Image.LANCZOS),((i%c)*w,(i//c)*h))
im.save(o,quality=88)

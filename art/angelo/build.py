"""/Applications/Angelo.app/Contents/MacOS/Angelo -b --factory-startup --python art/angelo/build.py -- [name-prefix ...]"""
import sys, os, time, glob, importlib, traceback
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); sys.dont_write_bytecode = True
import bpy; bpy.ops.wm.read_factory_settings(use_empty=True)
import kit
for f in sorted(glob.glob(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'm_*.py'))): importlib.import_module(os.path.basename(f)[:-3])
args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []; os.makedirs(kit.OUT, exist_ok=True); t = time.time(); tot = bad = 0
for n, f in kit.MODELS.items():
    if args and not any(n.startswith(a) or f.__module__ == 'm_' + a for a in args): continue
    try: k = kit.build(n); tot += k; print(f'OK {n} {k} tris')
    except Exception: bad += 1; print('FAIL', n); traceback.print_exc()
print(f'ANGELO built {tot} tris, {bad} failures, {time.time() - t:.1f}s')

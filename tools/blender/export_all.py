"""Regenerate the ENTIRE kit deterministically.
blender --background --python tools/blender/export_all.py -- --out DIR"""
import os, sys
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import _bkit as k
import build_furniture, build_kitchen, build_characters, build_environment, build_props

outdir = k.out_dir("assets/generated")
total = 0
for mod in (build_furniture, build_kitchen, build_characters, build_environment, build_props):
    total += len(k.build_all(mod.PIECES, outdir))
print("KIT TOTAL", total, "pieces ->", outdir)

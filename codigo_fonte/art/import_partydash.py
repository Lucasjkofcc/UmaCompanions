#!/usr/bin/env python3
"""Converte os sprites do Party Dash (baixados pelo usuário) para o formato do mod.
Uso: import_partydash.py <pasta_com_zips_extraidos> <pasta_saida>
Gera <id>_idle1..N.png e <id>_run1..N.png, todos virados para a direita,
recortados com uma caixa comum por personagem (pés na borda de baixo)."""
import os, re, sys
from PIL import Image

SRC, OUT = sys.argv[1], sys.argv[2]

PLAYABLE = {  # id do mod: (pasta, prefixo)
    "tachyon": ("Agnes_Tachyon", "agtc"),
    "golshi": ("Gold_Ship", "gosp"),
    "kitasan": ("Kitasan_Black", "kibl"),
    "mcqueen": ("Mejiro_McQueen", "memq"),
    "oguri": ("Oguri_Cap", "ogcp"),
    "suzuka": ("Silence_Suzuka", "sisz"),
    "spe": ("Special_Week", "spwe"),
    "teio": ("Tokai_Teio", "toti"),
    "cafe": ("Manhattan_Cafe", "maca"),
}


def frames_of(folder, prefix, anim):
    d = None
    for root, _, files in os.walk(os.path.join(SRC, folder)):
        if any(f.startswith(prefix + anim + "_") for f in files):
            d = root
            break
    pat = re.compile(re.escape(prefix + anim) + r"_(\d+)\.png(\.png)?$")
    fs = sorted((int(m.group(1)), f) for f in os.listdir(d) for m in [pat.match(f)] if m)
    return [Image.open(os.path.join(d, f)).convert("RGBA") for _, f in fs]


def slice_sheet(path, boxes):
    im = Image.open(path).convert("RGBA")
    return [im.crop(b) for b in boxes]


def export(id, idle, run, mirror):
    allf = idle + run
    # caixa comum: união dos pixels visíveis de todos os quadros
    l = t = 10 ** 9; r = b = 0
    for f in allf:
        bb = f.getbbox()
        if bb:
            l, t, r, b = min(l, bb[0]), min(t, bb[1]), max(r, bb[2]), max(b, bb[3])
    # centraliza horizontalmente em torno do meio do quadro para não "pular"
    cx = allf[0].width / 2
    half = max(cx - l, r - cx)
    box = (int(cx - half), t, int(cx + half + 0.5), b)
    for name, seq in (("idle", idle), ("run", run)):
        for i, f in enumerate(seq, 1):
            c = f.crop(box)
            if mirror:
                c = c.transpose(Image.FLIP_LEFT_RIGHT)
            c.save(os.path.join(OUT, "%s_%s%d.png" % (id, name, i)))
    return box


os.makedirs(OUT, exist_ok=True)
for id, (folder, prefix) in PLAYABLE.items():
    idle, run = frames_of(folder, prefix, "100"), frames_of(folder, prefix, "102")
    box = export(id, idle, run, mirror=True)   # originais olham para a esquerda
    print(id, "parada", len(idle), "correndo", len(run), "caixa", box)

# Urara: folha 416x64 = selo de crédito (até x=38) + 6 quadros de corrida de 64px, olhando para a esquerda
urara = os.path.join(SRC, "urara_sheet.png")
if os.path.exists(urara):
    run = slice_sheet(urara, [(39 + i * 64, 0, 103 + i * 64, 64) for i in range(6)])
    print("urara", export("urara", run[:1], run, mirror=True))

# Rice: folha 128x80 = faixa de crédito em cima + 2 quadros (sentada comendo), olhando para a esquerda
rice = os.path.join(SRC, "rice_sheet.png")
if os.path.exists(rice):
    fr = slice_sheet(rice, [(0, 20, 64, 80), (64, 20, 128, 80)])
    print("rice", export("rice", fr, fr, mirror=True))

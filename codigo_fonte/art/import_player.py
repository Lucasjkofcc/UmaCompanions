#!/usr/bin/env python3
"""Gera os sprites do modo "Jogar como" a partir dos ZIPs do Party Dash já extraídos.
Uso: python3 -I import_player.py <pasta_com_zips_extraidos> <pasta_sprites_do_mod>
Saída: <pasta_sprites_do_mod>/player/<id>/<estado><n>.png (quadros 64x64 inteiros, virados para a
DIREITA, fundo transparente) e info.txt com a linha de base (pés) e a altura da personagem parada.
Os quadros não são recortados: todas as animações do Party Dash usam a mesma tela de 64x64 com os pés
na mesma linha, então manter a tela inteira deixa as poses alinhadas entre si."""
import os, re, sys
from PIL import Image

SRC, OUT = sys.argv[1], os.path.join(sys.argv[2], "player")

PLAYABLE = {  # id do mod: prefixo dos arquivos
    "tachyon": "agtc", "cafe": "maca", "golshi": "gosp", "kitasan": "kibl", "mcqueen": "memq",
    "oguri": "ogcp", "suzuka": "sisz", "spe": "spwe", "teio": "toti",
}

# estado no mod: animação do Party Dash (mesma numeração para todas as personagens)
STATES = {
    "idle": "100", "walk": "101", "run": "102", "dash": "111",
    "jump": "151", "peak": "152", "fall": "153", "djump": "330", "land": "110",
    "wall": "812", "attack": "820", "attackup": "824", "attackdown": "830",
    "hurt": "310", "death": "320", "focus": "940", "cast": "870",
    "sit": "130", "lookup": "813", "emote": "601", "cheer": "202",
}


def find_dir(prefix):
    for root, _, files in os.walk(SRC):
        if any(f.startswith(prefix + "100_") for f in files):
            return root
    raise SystemExit("não achei os arquivos de " + prefix)


def frames(d, prefix, anim):
    pat = re.compile(re.escape(prefix + anim) + r"_(\d+)\.png(\.png)?$")
    fs = sorted((int(m.group(1)), f) for f in os.listdir(d) for m in [pat.match(f)] if m)
    return [Image.open(os.path.join(d, f)).convert("RGBA") for _, f in fs]


def clean(im):
    # Alguns quadros (Teio 870/940) vêm com fundo verde chapado em vez de transparente
    px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if a and g > 200 and r < 90 and b < 90:
                px[x, y] = (0, 0, 0, 0)
    return im.transpose(Image.FLIP_LEFT_RIGHT)  # os originais olham para a esquerda


for id, prefix in PLAYABLE.items():
    d = find_dir(prefix)
    out = os.path.join(OUT, id)
    os.makedirs(out, exist_ok=True)
    for f in os.listdir(out):
        os.remove(os.path.join(out, f))
    counts = []
    for state, anim in STATES.items():
        seq = [clean(f) for f in frames(d, prefix, anim)]
        for i, f in enumerate(seq, 1):
            f.save(os.path.join(out, "%s%d.png" % (state, i)))
        counts.append("%s=%d" % (state, len(seq)))
    # pés = linha mais baixa visível nos quadros parados; altura = do topo da cabeça aos pés
    idle = [clean(f) for f in frames(d, prefix, "100")]
    top = min(f.getbbox()[1] for f in idle)
    bottom = max(f.getbbox()[3] for f in idle)
    with open(os.path.join(out, "info.txt"), "w") as fh:
        fh.write("baseline=%d\nheight=%d\n" % (idle[0].height - bottom, bottom - top))
    print(id, "base", idle[0].height - bottom, "altura", bottom - top, " ".join(counts))

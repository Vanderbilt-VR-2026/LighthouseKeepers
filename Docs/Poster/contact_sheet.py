#!/usr/bin/env python3
"""Review contact sheets only; this does not start the poster layout.

Run: python3 -m pip install Pillow==12.0.0
     python3 Docs/Poster/contact_sheet.py
"""
from pathlib import Path
from math import ceil
from PIL import Image, ImageDraw, ImageFont, ImageOps

HERE = Path(__file__).resolve().parent
VERDICTS = {
    "01-hero-a": "Alternate: clean tower silhouette; less ship separation.",
    "01-hero-b": "Cut: the House obscures the ship.",
    "01-hero-c": "Select: strongest tower / ship separation. Rain still stylized.",
    "02-beacon": "Select: actual gallery wheel and ship; lift hand detail for print.",
    "03-pipe": "Reshoot: wrench is seated, but wall and shoulder dominate.",
    "04-generator-a": "Select: starter action and warm metal; labels remain busy.",
    "04-generator-b": "Alternate: good depth, hand and cord too dark.",
    "04-generator-c": "Cut: foreground body hides the action.",
    "05-radio": "Select: clear dial action and warm meters.",
    "06-crew-a": "Conditional: two distinct keepers; assist hand needs more light.",
    "06-crew-b": "Cut: faces too bright and bodies overlap.",
    "06-crew-c": "Cut: clipped foreground figure and hidden controls.",
    "07-verticality": "Detail only: one enclosed flight, not all four floors.",
    "08-house": "Backup: real job board / tools; not the requested prop vignette.",
}
SELECTED = ["01-hero-c", "02-beacon", "03-pipe", "04-generator-a",
            "05-radio", "06-crew-a", "07-verticality", "08-house"]


def font(size, bold=False):
    candidates = [Path("/System/Library/Fonts/Supplemental") / ("Arial Bold.ttf" if bold else "Arial.ttf"),
                  Path("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf" if bold else
                       "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf")]
    for path in candidates:
        if path.exists():
            return ImageFont.truetype(str(path), size)
    return ImageFont.load_default(size=size)


def wrapped(draw, text, x, y, width, face, color):
    line = ""
    for word in text.split():
        trial = (line + " " + word).strip()
        if line and draw.textlength(trial, font=face) > width:
            draw.text((x, y), line, font=face, fill=color)
            line = word
            y += 31
        else:
            line = trial
    draw.text((x, y), line, font=face, fill=color)


def render(names, columns, tile_width, filename):
    margin, gap, top = 36, 24, 132
    picture_h = round(tile_width * 9 / 16)
    tile_h = picture_h + 112
    w = margin * 2 + columns * tile_width + (columns - 1) * gap
    h = top + ceil(len(names) / columns) * (tile_h + gap) + margin
    canvas = Image.new("RGB", (w, h), "#0A1219")
    draw = ImageDraw.Draw(canvas)
    draw.text((margin, 25), "LIGHTHOUSE KEEPERS / PART A CAPTURE REVIEW", font=font(39, True), fill="#EDF2F5")
    draw.text((margin, 80), "Staged Unity Editor renders · source 9db0a8b6 · capture-only lighting · no AI imagery", font=font(24), fill="#A8BAC6")
    for n, name in enumerate(names):
        x = margin + (n % columns) * (tile_width + gap)
        y = top + (n // columns) * (tile_h + gap)
        with Image.open(HERE / "img" / (name + ".png")) as source:
            reduced = ImageOps.contain(source.convert("RGB"), (tile_width, picture_h), Image.Resampling.LANCZOS)
            canvas.paste(reduced, (x + (tile_width - reduced.width) // 2, y + (picture_h - reduced.height) // 2))
        draw.rectangle((x, y, x + tile_width, y + picture_h), outline="#1B2B38", width=2)
        draw.text((x, y + picture_h + 12), name, font=font(27, True), fill="#F2A93B")
        wrapped(draw, VERDICTS[name], x, y + picture_h + 49, tile_width, font(24), "#EDF2F5")
    canvas.save(HERE / filename)
    print(HERE / filename)


if __name__ == "__main__":
    render(SELECTED, 2, 960, "contact-sheet.png")
    render(list(VERDICTS), 3, 720, "contact-sheet-all.png")

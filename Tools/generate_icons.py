"""Draw original, resolution-independent UI icons for Back to Atoms."""
from pathlib import Path
from PIL import Image, ImageDraw

OUT = Path(__file__).resolve().parents[1] / "Assets" / "Art" / "Icons"
OUT.mkdir(parents=True, exist_ok=True)
S = 4
INK = (47, 58, 64, 255)
MINT = (95, 191, 138, 255)
BLUE = (111, 168, 220, 255)


def pt(values):
    return tuple(int(v * S) for v in values)


def base():
    image = Image.new("RGBA", (128 * S, 128 * S), (0, 0, 0, 0))
    return image, ImageDraw.Draw(image)


def save(name, image):
    image.resize((128, 128), Image.Resampling.LANCZOS).save(OUT / f"{name}.png")


im, d = base()
d.rounded_rectangle(pt((48, 77, 80, 111)), radius=9*S, fill=INK)
d.polygon([pt(p) for p in [(52, 78), (63, 13), (75, 78)]], fill=(226, 235, 233, 255), outline=INK)
d.line([pt((52, 78)), pt((75, 78))], fill=INK, width=7*S)
d.line([pt((55, 94)), pt((73, 94))], fill=MINT, width=5*S)
save("knife", im)

im, d = base()
d.rounded_rectangle(pt((34, 10, 94, 23)), radius=5*S, fill=INK)
d.polygon([pt(p) for p in [(38, 29), (90, 29), (82, 80), (46, 80)]], fill=(205, 223, 237, 255), outline=INK)
d.line([pt((38, 29)), pt((90, 29))], fill=INK, width=6*S)
d.ellipse(pt((57, 46, 70, 59)), fill=MINT)
d.rounded_rectangle(pt((39, 83, 89, 114)), radius=7*S, fill=INK)
d.ellipse(pt((58, 91, 70, 103)), fill=BLUE)
save("blender", im)

im, d = base()
d.rounded_rectangle(pt((37, 60, 80, 111)), radius=9*S, fill=INK)
d.polygon([pt(p) for p in [(60, 61), (70, 35), (86, 40), (77, 68)]], fill=BLUE, outline=INK)
d.line([pt((75, 34)), pt((101, 25))], fill=INK, width=8*S)
d.polygon([pt(p) for p in [(101, 25), (107, 11), (115, 24), (109, 35)]], fill=(255, 122, 47, 255))
d.line([pt((43, 88)), pt((73, 88))], fill=MINT, width=5*S)
save("torch", im)

im, d = base()
d.rounded_rectangle(pt((27, 28, 101, 110)), radius=10*S, fill=(232, 242, 238, 255), outline=INK, width=7*S)
d.rectangle(pt((49, 18, 79, 30)), fill=INK)
d.polygon([pt(p) for p in [(70, 42), (51, 70), (64, 70), (55, 96), (83, 62), (68, 62)]], fill=BLUE)
save("battery", im)

im, d = base()
d.polygon([pt(p) for p in [(14, 29), (57, 34), (57, 105), (14, 99)]], fill=(244, 246, 245, 255), outline=INK)
d.polygon([pt(p) for p in [(114, 29), (71, 34), (71, 105), (114, 99)]], fill=(244, 246, 245, 255), outline=INK)
d.line([pt((64, 34)), pt((64, 109))], fill=INK, width=7*S)
d.line([pt((24, 48)), pt((47, 51))], fill=MINT, width=5*S)
d.line([pt((81, 51)), pt((104, 48))], fill=MINT, width=5*S)
save("collection", im)

im, d = base()
for angle in (0, 60, -60):
    layer = Image.new("RGBA", im.size, (0, 0, 0, 0))
    ld = ImageDraw.Draw(layer)
    ld.ellipse(pt((19, 48, 109, 80)), outline=INK, width=5*S)
    im.alpha_composite(layer.rotate(angle, Image.Resampling.BICUBIC))
d = ImageDraw.Draw(im)
d.ellipse(pt((55, 55, 73, 73)), fill=MINT)
save("atom", im)

im, d = base()
for y in (35, 64, 93):
    d.rounded_rectangle(pt((23, y-5, 105, y+5)), radius=5*S, fill=INK)
save("menu", im)

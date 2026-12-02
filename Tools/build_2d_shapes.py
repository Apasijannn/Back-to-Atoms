"""Render small reusable, tint-friendly 2D game shapes from authored geometry."""

from pathlib import Path
from math import cos, sin, pi
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parents[1] / "Assets" / "Art"
S = 4
WHITE = (251, 253, 252, 255)
LIGHT = (226, 235, 234, 255)
MID = (188, 203, 204, 255)
DARK = (143, 163, 167, 255)


def new():
    im = Image.new("RGBA", (512*S, 512*S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im, "RGBA")


def poly(d, pts, fill):
    d.polygon([(int(x*S), int(y*S)) for x, y in pts], fill=fill)


def ell(d, box, fill, outline=None, width=1):
    d.ellipse(tuple(int(v*S) for v in box), fill=fill,
              outline=outline, width=int(width*S))


def line(d, pts, fill, width):
    d.line([(int(x*S), int(y*S)) for x, y in pts], fill=fill,
           width=int(width*S), joint="curve")


def arc(d, box, a, b, fill, width):
    d.arc(tuple(int(v*S) for v in box), a, b, fill=fill, width=int(width*S))


def star(cx, cy, outer, inner, points=8, rotation=-pi/2):
    return [(cx + (outer if i % 2 == 0 else inner) * cos(rotation+i*pi/points),
             cy + (outer if i % 2 == 0 else inner) * sin(rotation+i*pi/points))
            for i in range(points*2)]


def save(im, folder, name):
    path = ROOT / folder / (name + ".png")
    path.parent.mkdir(parents=True, exist_ok=True)
    im.resize((512, 512), Image.Resampling.LANCZOS).save(path)


# Universal item silhouettes. Each remains neutral so Unity's data tint supplies color.
im,d=new(); ell(d,(46,286,466,442),LIGHT); poly(d,[(52,392),(78,350),(121,318),(145,354),(175,300),(205,332),(243,274),(278,317),(313,290),(342,325),(383,310),(425,352),(455,398),(430,423),(82,423)],WHITE); poly(d,[(80,411),(130,384),(171,403),(215,362),(256,390),(316,357),(371,395),(428,413),(421,431),(91,431)],MID); ell(d,(128,332,163,346),WHITE); ell(d,(302,323,340,337),WHITE); save(im,"Universal","uni_tumpukan")
im,d=new(); ell(d,(31,318,482,441),MID); ell(d,(56,298,441,426),LIGHT); ell(d,(103,312,394,386),WHITE); ell(d,(378,350,471,410),LIGHT); ell(d,(58,357,149,407),LIGHT); arc(d,(118,315,354,369),187,342,WHITE,12); save(im,"Universal","uni_genangan")
im,d=new();
for x,y,r in [(112,373,37),(172,333,36),(244,373,33),(315,316,43),(387,371,40),(265,292,26),(190,397,27),(351,408,25)]:
    ell(d,(x-r,y-r*.55,x+r,y+r*.55),MID)
    ell(d,(x-r,y-r*.72,x+r,y+r*.20),LIGHT)
    ell(d,(x-r*.45,y-r*.5,x+r*.13,y-r*.27),WHITE)
save(im,"Universal","uni_butiran")
im,d=new();
for pts in [[(60,359),(145,307),(222,332),(143,395)],[(189,382),(284,295),(349,316),(270,409)],[(311,361),(387,308),(452,344),(382,399)]]:
    poly(d,[(x,y+14) for x,y in pts],MID); poly(d,pts,LIGHT)
    line(d,[pts[0],pts[1]],WHITE,8)
save(im,"Universal","uni_keping")
im,d=new();
for box in [(81,217,291,407),(185,156,404,375),(310,223,473,404),(67,311,440,444)]:
    ell(d,box,(219,230,229,181))
for box in [(127,244,287,371),(230,188,374,318),(324,257,423,359)]:
    ell(d,box,(244,249,247,110))
arc(d,(113,236,281,362),207,311,WHITE,10); save(im,"Universal","uni_awan_gas")

def bubbles(count,name):
    im,d=new()
    specs=[(122,319,70),(256,245,79),(380,347,64),(216,389,45),(363,208,44),(112,209,39),(297,385,43),(429,266,32),(298,154,29)]
    if count==3: specs=[(138,341,69),(268,238,91),(386,366,56)]
    for x,y,r in specs[:count]:
        ell(d,(x-r,y-r,x+r,y+r),(229,243,246,50),LIGHT,7)
        arc(d,(x-r+13,y-r+13,x+r-13,y+r-13),193,275,WHITE,9)
        ell(d,(x+r*.35,y-r*.37,x+r*.53,y-r*.19),WHITE)
    save(im,"Universal",name)
bubbles(9,"uni_gelembung_banyak"); bubbles(3,"uni_gelembung_sedikit")
im,d=new(); poly(d,[(51,406),(95,356),(133,369),(175,312),(207,351),(248,302),(279,343),(321,314),(368,356),(414,339),(462,406),(428,435),(83,435)],MID); poly(d,[(89,389),(132,347),(183,371),(221,323),(257,349),(302,330),(361,365),(405,356),(431,398),(410,420),(104,418)],LIGHT); ell(d,(180,350,216,361),WHITE); save(im,"Universal","uni_sampah")
im,d=new(); ell(d,(24,351,488,447),WHITE); save(im,"Universal","uni_bayangan")

# A generic clear glass uses a separately tintable liquid layer.
im,d=new(); poly(d,[(126,150),(386,150),(362,413),(336,440),(176,440),(150,413)],(233,244,245,96)); ell(d,(126,119,386,191),(247,253,252,190)); ell(d,(144,137,368,179),(0,0,0,0)); line(d,[(126,156),(151,413),(175,437),(338,437),(362,413),(386,156)],WHITE,14); ell(d,(170,418,342,445),(235,248,249,110)); save(im,"Universal","uni_gelas")
im,d=new(); poly(d,[(151,260),(362,260),(343,410),(327,426),(182,426),(169,410)],LIGHT); ell(d,(151,242,362,280),WHITE); save(im,"Universal","uni_gelas__isi")

# Short procedural VFX, drawn in white/grey for tinting in ItemVisualLibrary.
im,d=new(); poly(d,[(254,56),(344,172),(330,248),(388,207),(377,347),(314,424),(204,450),(130,381),(123,268),(198,315),(183,203)],MID); poly(d,[(249,112),(307,230),(286,291),(344,273),(330,373),(269,429),(200,398),(170,331),(210,345),(216,254)],WHITE); poly(d,[(253,238),(289,321),(271,386),(226,386),(209,347)],(255,255,255,255)); save(im,"VFX","vfx_nyala")
im,d=new(); poly(d,star(256,260,180,57,9),LIGHT); poly(d,star(256,260,112,38,9),WHITE); save(im,"VFX","vfx_letupan")
im,d=new(); poly(d,star(246,256,123,22,4),WHITE); save(im,"VFX","vfx_bara")
im,d=new();
for x,y,r in [(141,234,53),(306,168,60),(349,337,43),(223,369,36)]:
    poly(d,star(x,y,r,r*.2,4),WHITE)
save(im,"VFX","vfx_percikan")
im,d=new(); poly(d,star(256,256,173,22,4),LIGHT); poly(d,star(256,256,100,12,4),WHITE); ell(d,(235,235,277,277),WHITE); save(im,"VFX","vfx_kilau")
im,d=new(); poly(d,[(77,359),(402,126),(438,159),(111,394)],WHITE); poly(d,[(97,395),(414,178),(422,196),(114,412)],LIGHT); save(im,"VFX","vfx_sayatan")
im,d=new(); arc(d,(87,101,425,424),20,296,WHITE,20); arc(d,(154,170,362,359),204,510,LIGHT,19); arc(d,(214,217,307,303),5,312,WHITE,15); save(im,"VFX","vfx_pusaran")
im,d=new(); poly(d,[(238,57),(127,258),(233,241),(190,457),(385,204),(278,228),(329,57)],WHITE); poly(d,[(211,166),(166,242),(261,228),(226,344),(341,199),(253,217),(280,166)],LIGHT); save(im,"VFX","vfx_setrum")
im,d=new(); line(d,[(69,344),(324,344)],WHITE,15); line(d,[(143,301),(454,301)],LIGHT,13); line(d,[(210,391),(401,391)],WHITE,10); save(im,"VFX","vfx_garis_aksi")
im,d=new(); ell(d,(95,160,417,409),(240,248,249,72),LIGHT,8); arc(d,(139,194,363,371),189,297,WHITE,12); save(im,"VFX","vfx_cahaya")
im,d=new(); ell(d,(122,124,390,392),(228,245,250,60),WHITE,8); arc(d,(154,155,357,359),195,277,WHITE,15); save(im,"VFX","vfx_gelembung_sabun")
im,d=new();
for box in [(103,254,261,422),(224,201,393,394),(151,132,342,299)]: ell(d,box,(229,237,236,145))
save(im,"VFX","vfx_asap_padam")

# Small distinct solids that are more reliable as hand-built flat shapes.
im,d=new();
for start,end in [((95,396),(391,169)),((120,402),(413,245)),((145,409),(432,317))]:
    line(d,[start,end],(180,129,77,255),19)
    line(d,[(start[0]+3,start[1]-4),(end[0]-4,end[1]-4)],(225,182,119,255),11)
    ell(d,(end[0]-12,end[1]-12,end[0]+13,end[1]+13),(139,94,64,255))
save(im,"Items/L1","item_lidi")
im,d=new();
for pts in [[(84,355),(192,281),(251,344),(201,412)],[(243,235),(330,184),(395,264),(332,320)],[(308,365),(400,334),(449,409),(359,440)]]:
    poly(d,[(x+9,y+13) for x,y in pts],(75,139,82,255)); poly(d,pts,(148,204,145,255))
    line(d,[pts[0],pts[2]],(87,153,92,255),6)
save(im,"Items/L1","item_potongan_daun")

# Eight clearly different silhouettes for failed interactions.
im,d=new();
for pts in [[(95,337),(145,304),(180,332),(125,377)],[(181,367),(232,298),(258,345),(211,397)],[(276,338),(338,296),(365,351),(313,389)],[(354,380),(405,335),(444,389),(391,420)]]:
    poly(d,[(x,y+9) for x,y in pts],MID); poly(d,pts,LIGHT); line(d,[pts[0],pts[1]],WHITE,6)
save(im,"Universal","uni_cacahan")
im,d=new(); ell(d,(62,322,458,433),MID); ell(d,(76,298,440,410),LIGHT); ell(d,(141,280,305,360),WHITE); ell(d,(302,328,369,360),WHITE); save(im,"Universal","uni_bubur")
im,d=new();
for pts in [[(95,370),(162,303),(203,355)],[(188,402),(261,298),(285,384)],[(291,371),(376,310),(415,394)],[(243,320),(302,265),(341,329)]]:
    poly(d,[(x,y+14) for x,y in pts],MID); poly(d,pts,WHITE)
save(im,"Universal","uni_serpihan")
im,d=new(); poly(d,[(71,412),(109,372),(147,384),(187,319),(222,351),(275,302),(312,354),(357,327),(407,376),(447,416)],MID); poly(d,[(97,398),(145,350),(178,366),(221,332),(263,356),(304,329),(354,361),(404,393)],LIGHT); ell(d,(222,331,258,346),WHITE); save(im,"Universal","uni_abu")
im,d=new(); poly(d,[(80,411),(116,336),(182,354),(222,288),(282,314),(330,294),(405,349),(445,415)],MID); poly(d,[(113,390),(171,341),(212,363),(262,317),(301,352),(353,329),(411,394)],LIGHT); line(d,[(178,352),(206,368),(231,357)],WHITE,6); save(im,"Universal","uni_hangus")
im,d=new(); poly(d,[(92,384),(183,290),(343,310),(430,390),(347,427),(150,423)],MID); poly(d,[(112,371),(190,302),(328,321),(405,382),(332,403),(158,402)],LIGHT); line(d,[(173,344),(332,359)],WHITE,10); save(im,"Universal","uni_logam")
im,d=new(); ell(d,(62,333,453,427),MID); ell(d,(74,312,437,408),LIGHT)
for x,y,r in [(154,325,32),(235,302,36),(316,325,31),(190,368,24),(355,371,24)]:
    ell(d,(x-r,y-r,x+r,y+r),(230,243,243,58),WHITE,6)
save(im,"Universal","uni_buih")
im,d=new(); ell(d,(73,323,454,436),MID); poly(d,[(93,375),(151,326),(202,345),(251,302),(304,348),(359,324),(432,389),(403,414),(115,416)],LIGHT)
for x,y in [(163,357),(241,341),(338,375)]: ell(d,(x-15,y-9,x+16,y+10),WHITE)
save(im,"Universal","uni_campuran")

print("Generated universal, VFX, and small item sprites under", ROOT)

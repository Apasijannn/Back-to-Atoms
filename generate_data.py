import json
from pathlib import Path

root = Path(__file__).parent / 'Assets' / 'Data'
root.mkdir(parents=True, exist_ok=True)
rows = '''
pisang|Pisang|food|
daging_pisang|Daging pisang|food|
kulit_pisang|Kulit pisang|food|
arang_pisang|Arang pisang|hard|
serbuk_arang|Serbuk arang|hard|C
es_batu|Segelas es batu|liquid|
segelas_air|Segelas air|liquid|
air|Air|liquid|
uap_air|Uap air|gas|
gelembung_banyak|Gelembung banyak|gas|
gelembung_sedikit|Gelembung sedikit|gas|
letupan_pop|Letupan "pop"|effect|H
nyala_api_membesar|Nyala api membesar|effect|O
garam|Garam|hard|
garam_leleh|Garam leleh|liquid|
butiran_logam_lunak|Butiran logam lunak|metal|
irisan_logam|Irisan logam mengilap|metal|
gas_hijau_pucat|Gas hijau pucat|gas|
nyala_kuning|Desisan + nyala kuning|effect|Na
air_garam|Air garam|liquid|
gelembung_gas|Gelembung gas|gas|
kulit_pisang_pucat|Kulit pisang memucat|food|Cl
gula|Gula|food|
karamel|Karamel|food|
arang_gula|Arang gula|hard|
serpihan_arang|Serpihan arang|hard|C
lemon|Lemon|food|
potongan_lemon|Potongan lemon|food|
air_lemon|Air lemon|liquid|
lidi|Lidi|hard|
lidi_membara|Lidi membara|hard|
api_menyala_lagi|Api menyala lagi|effect|O
air_laut|Air laut|liquid|
kristal_garam|Kristal garam|hard|
daun|Daun|food|
potongan_daun|Potongan daun|food|
daun_memucat|Daun memucat|food|Cl
trash_cacahan|Cacahan|trash|
trash_bubur|Bubur basi|trash|
trash_serpihan|Serpihan rongsok|trash|
trash_abu|Abu gosong|trash|
trash_hangus|Benda hangus|trash|
trash_logam|Logam hangus|trash|
trash_buih|Cairan berbuih|trash|
trash_campuran|Campuran kotor|trash|
'''
items = [dict(zip(('id','name','category','element'), (a,b,c,d or None))) for a,b,c,d in (line.split('|') for line in rows.strip().splitlines())]

def recipe(line):
    left, right = line.split('>')
    a, b = left.strip().split('+')
    return {'a':a.strip(),'b':b.strip(),'out':[v.strip() for v in right.split('+')]}

routes_text = {
('C',1): 'pisang+knife>daging_pisang+kulit_pisang;daging_pisang+torch>arang_pisang;arang_pisang+blender>serbuk_arang',
('H',1): 'es_batu+torch>segelas_air;segelas_air+battery>gelembung_banyak+gelembung_sedikit;gelembung_banyak+torch>letupan_pop+uap_air',
('O',1): 'air+torch>uap_air;uap_air+battery>gelembung_banyak+gelembung_sedikit;gelembung_sedikit+torch>nyala_api_membesar',
('Na',1): 'garam+torch>garam_leleh;garam_leleh+battery>butiran_logam_lunak+gas_hijau_pucat;butiran_logam_lunak+knife>irisan_logam;irisan_logam+air>nyala_kuning',
('Cl',1): 'garam+air>air_garam;air_garam+battery>gas_hijau_pucat+gelembung_gas;gas_hijau_pucat+pisang>kulit_pisang_pucat',
('C',2): 'gula+torch>karamel;karamel+torch>arang_gula;arang_gula+knife>serpihan_arang',
('H',2): 'lemon+knife>potongan_lemon;potongan_lemon+blender>air_lemon;air_lemon+battery>gelembung_gas;gelembung_gas+torch>letupan_pop',
('O',2): 'es_batu+torch>segelas_air;segelas_air+battery>gelembung_banyak+gelembung_sedikit;lidi+torch>lidi_membara;lidi_membara+gelembung_sedikit>api_menyala_lagi',
('Na',2): 'air_laut+torch>kristal_garam;kristal_garam+torch>garam_leleh;garam_leleh+battery>butiran_logam_lunak+gas_hijau_pucat;butiran_logam_lunak+knife>irisan_logam;irisan_logam+air_laut>nyala_kuning',
('Cl',2): 'daun+knife>potongan_daun;air_laut+battery>gas_hijau_pucat+gelembung_gas;gas_hijau_pucat+potongan_daun>daun_memucat',
}
routes = [{'element':e,'box':box,'steps':[recipe(x) for x in seq.split(';')]} for (e,box),seq in routes_text.items()]
recipes = []
seen = set()
for route in routes:
    for step in route['steps']:
        key = tuple(sorted((step['a'],step['b'])))
        if key not in seen:
            seen.add(key)
            recipes.append(step)

def counts(raw):
    return [{'id':x.split(':')[0], 'count':int(x.split(':')[1]) if ':' in x else 1} for x in raw.split()]

hints_text = {
('C',1):'Isi buah kuning, kalau dipanggang terlalu lama, jadi hitam.',
('C',2):'Yang manis, kalau dibakar, jadi hitam.',
('H',1):'Es yang dicairkan lalu disetrum melepas gelembung yang meletup kalau kena api.',
('H',2):'Yang asam diperas dan disetrum. Gelembungnya diuji dengan api.',
('O',1):'Air yang dipanaskan lalu disetrum melepas gelembung. Yang sedikit membuat api makin besar.',
('O',2):'Yang beku dicairkan dulu. Lidi yang membara menyala lagi di gelembung yang lebih sedikit.',
('Na',1):'Kristal dapur yang meleleh lalu disetrum menyisakan logam selunak mentega.',
('Na',2):'Air laut dikeringkan, dilelehkan, lalu disetrum. Logamnya bisa diiris.',
('Cl',1):'Larutkan si asin, setrum, lalu cari gas yang memudarkan kulit kuning.',
('Cl',2):'Laut yang disetrum melepas gas hijau pucat yang memucatkan daun.',
}
cards = [
('C',6,'Karbon','Arang yang kamu buat hampir seluruhnya karbon.'),
('H',1,'Hidrogen','Gas paling ringan. Bunyi "pop" adalah tanda hidrogen terbakar.'),
('O',8,'Oksigen','Api menyala lebih besar karena oksigen membantu pembakaran.'),
('Na',11,'Natrium','Logam yang cukup lunak untuk dipotong pisau dan bereaksi keras dengan air.'),
('Cl',17,'Klorin','Gas hijau pucat yang bisa memudarkan warna. Bersama natrium, ia membentuk garam dapur.'),
]
level = {
 'levelId':1,'name':'Dapur pagi','targets':['C','H','O','Na','Cl'],'items':items,
 'recipes':recipes,'routes':routes,
 'box1':counts('pisang:2 es_batu air:3 garam:2'),
 'box2':[{'element':e,'items':counts(raw)} for e,raw in [('C','gula'),('H','lemon'),('O','es_batu lidi'),('Na','air_laut:2'),('Cl','air_laut daun')]],
 'hints':[{'element':e,'box':box,'text':txt} for (e,box),txt in hints_text.items()],
 'elementCards':[dict(zip(('symbol','number','name','fact'),card)) for card in cards]
}
(root/'level1.json').write_text(json.dumps(level,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

trash = {
 'toolRules':[
  {'tool':'knife','category':'food','output':'trash_cacahan','consume':True},
  *[{'tool':'knife','category':c,'output':None,'consume':False} for c in ('hard','liquid','gas','metal')],
  {'tool':'blender','category':'food','output':'trash_bubur','consume':True},
  *[{'tool':'blender','category':c,'output':'trash_serpihan','consume':True} for c in ('hard','metal')],
  {'tool':'blender','category':'liquid','output':None,'consume':False},
  {'tool':'blender','category':'gas','output':None,'consume':True},
  {'tool':'torch','category':'food','output':'trash_abu','consume':True},
  *[{'tool':'torch','category':c,'output':'trash_hangus','consume':True} for c in ('hard','metal')],
  {'tool':'torch','category':'liquid','output':None,'consume':True},
  *[{'tool':'battery','category':c,'output':None,'consume':False} for c in ('food','hard')],
  {'tool':'battery','category':'metal','output':'trash_logam','consume':True},
  {'tool':'battery','category':'liquid','output':'trash_buih','consume':True},
 ],
 'combineWithoutRecipe':{'output':'trash_campuran','consume':True},
 'unchangedCategories':['trash','effect']
}
(root/'trash_rules.json').write_text(json.dumps(trash,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

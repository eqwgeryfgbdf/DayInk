from pathlib import Path
import json
from zipfile import ZipFile, ZIP_DEFLATED
dest=Path("examples")
dest.mkdir(exist_ok=True)
manifest=dict(schema_version=1,id="aurora",name="極光飄雪",version="1.0",author="EMO Lab",license="隨附使用",theme_tags=["christmas","term24"],scene_type="layered",
    preview="preview.jpg",assets=["assets/aurora.jpg"],render=dict(particles="snow",day_night=True),
    layers=[dict(file="assets/aurora.jpg",motion=0,rotation=0,zoom=0,opacity=1,seconds=30)])
(dest/"manifest.json").write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding="utf8")
with ZipFile(dest/'aurora.chronowall','w',ZIP_DEFLATED) as pack:
    pack.write(dest/'manifest.json','manifest.json')
    for member in ('preview.jpg','assets/aurora.jpg'):
        pack.write('assets/Tide.jpg',member)

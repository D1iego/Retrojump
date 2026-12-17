from pathlib import Path
import base64, json, zipfile, re, sys

root = Path(__file__).resolve().parent
project = root.parent
game = project / 'Builds' / 'RetroJump'
out = project / 'Builds'
out.mkdir(exist_ok=True)
def encoded(p):
    return base64.b64encode(p.read_bytes()).decode('ascii')
def page():
    html = (root/'player.html').read_text('utf-8')
    for tag,path in [('__TITLE__','Imagenes/unnamed-removebg-preview.png'),('__BOT__','Heroe/ROBO WITH HANDS.png')]:
        html=html.replace(tag,'data:image/png;base64,'+encoded(project/'Assets'/path))
    return html
files={}
inline={}
for key,pattern,mime in [('loaderUrl','*.loader.js','text/javascript'),('dataUrl','*.data*','application/octet-stream'),('frameworkUrl','*.framework.js*','text/javascript'),('codeUrl','*.wasm*','application/wasm')]:
    paths=[p for p in (game/'Build').glob(pattern) if p.is_file() and 'symbols' not in p.name]
    assert len(paths)==1,paths
    p=paths[0]
    files[key]=p.relative_to(game).as_posix()
    inline[key]=dict(type=mime,content=encoded(p))
    print(key,p.name,p.stat().st_size)
assert not any(p.is_file() for p in (game/'StreamingAssets').rglob('*'))
html=page()
web=html.replace('__FILES__',json.dumps(files))
(game/'index.html').write_text(web,'utf-8')
(out/'RetroJump.html').write_text(html.replace('__FILES__',json.dumps(inline)),'utf-8')
with zipfile.ZipFile(out/'RetroJump-Web.zip','w',compression=zipfile.ZIP_DEFLATED,compresslevel=3) as z:
    for path in ['index.html',*files.values()]:z.write(game/path,path)
print('Web lista')

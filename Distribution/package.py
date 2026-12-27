"""Run with Python 3 after the corresponding PlatformBuild method."""
from pathlib import Path
import sys, shutil, zipfile, struct, plistlib, hashlib, re

src = Path(__file__).resolve().parent
root = src.parent
builds = root/'Builds'
out = builds/'Packages'
out.mkdir(parents=True,exist_ok=True)
assets = root/'Assets'
credits = [assets/'Fathom/Credits.txt', assets/'Whitewater/Grab3D-License.txt', assets/'Biosphere/OFL.txt']

def web():
    game = builds/'Web'
    page = out/'Play'
    page.mkdir(exist_ok=True)
    for item in credits + [src/'sea.png',src/'fin.svg']:
        shutil.copyfile(item,page/item.name)
    (page/'.nojekyll').touch()
    files = game/'Build'
    destination = page/'Build'
    destination.mkdir(exist_ok=True)
    html = (src/'index.html').read_text(encoding='utf8')
    current=set()
    for name,pattern in [('LOADER','*.loader.js'),('DATA','*.data*'),('FRAMEWORK','*.framework.js*'),('CODE','*.wasm*')]:
        file, = files.glob(pattern)
        print(file.name,file.stat().st_size)
        if file.stat().st_size>=100*1024**2:
            raise ValueError('Asset exceeds GitHub limit')
        digest = hashlib.sha256(file.read_bytes()).hexdigest()[:10]
        versioned = digest + '-' + file.name
        current.add(versioned)
        shutil.copyfile(file,destination/versioned)
        html=html.replace('@'+name+'@',versioned)
    if (game/'StreamingAssets').exists():
        shutil.copytree(game/'StreamingAssets',page/'StreamingAssets',dirs_exist_ok=True)
    (page/'index.html').write_text(html,encoding='utf8')
    for old in destination.iterdir():
        if old.name not in current and re.fullmatch(r'[0-9a-f]{10}-Web\.(loader\.js|(data|framework\.js|wasm)\.unityweb)',old.name):
            old.unlink()

def mac():
    app = builds/'Mac/StillSea.app'
    info = plistlib.loads((app/'Contents/Info.plist').read_bytes())
    print({k:info.get(k) for k in ('CFBundleIdentifier','CFBundleExecutable','CFBundleShortVersionString','LSMinimumSystemVersion')})
    binary = app/'Contents/MacOS'/info['CFBundleExecutable']
    with binary.open('rb') as exe:
        magic,num = struct.unpack('>II',exe.read(8))
        assert magic in (0xcafebabe,0xcafebabf) and num==2
        cpus={struct.unpack_from('>I',exe.read(20 if magic==0xcafebabe else 32))[0] for _ in range(num)}
        assert cpus=={0x1000007,0x100000c},cpus
    assert (app/'Contents/Resources/Data/level0').exists()
    assert (app/'Contents/_CodeSignature/CodeResources').is_file()
    archive = out/'StillSea-1.4-macOS.zip'
    def add(z,name,source,mode=0o644):
        entry=zipfile.ZipInfo(name)
        entry.create_system=3
        entry.external_attr=((0o100000|mode)<<16)
        if source is None:
            entry.external_attr=(0o40755<<16)|16
            z.writestr(entry,b'')
        else:
            entry.compress_type=zipfile.ZIP_DEFLATED
            with z.open(entry,'w') as dest, source.open('rb') as stream:
                shutil.copyfileobj(stream,dest,1024*1024)
    with zipfile.ZipFile(archive,'w') as z:
        for file in [app]+sorted(app.rglob('*')):
            name=file.relative_to(app.parent).as_posix()
            if file.is_dir():
                add(z,name+'/',None)
                continue
            with file.open('rb') as f:
                magic=f.read(4)
            native=magic.hex() in ('cafebabe','cafebabf','cffaedfe','feedfacf','cefaedfe') or magic[:2]==b'#!'
            add(z,name,file,0o755 if native else 0o644)
        for item in credits: add(z,item.name,item)
        add(z,'试玩说明.txt',src/'mac.txt')
    with zipfile.ZipFile(archive) as z:
        assert z.testzip() is None
        assert (z.getinfo(binary.relative_to(app.parent).as_posix()).external_attr>>16)&0o111==0o111
        assert not any('ButDontShip' in name or 'BackUp' in name for name in z.namelist())
        print(len(z.infolist()),'entries,',archive.stat().st_size,'bytes',hashlib.sha256(archive.read_bytes()).hexdigest())

if __name__=='__main__':
    {'web':web,'mac':mac}[sys.argv[1]]()

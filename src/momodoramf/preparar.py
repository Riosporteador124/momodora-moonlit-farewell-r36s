#!/usr/bin/env python3
from pathlib import Path
import argparse, hashlib, sys, os, json, tarfile, shutil, subprocess
here=Path(__file__).resolve().parent
t=here/'tools'
sys.path.insert(0,str(t))
meta=json.loads((t/'inputs.json').read_text(encoding='utf8'))
ver=meta['unity_version']
def report(n,title,detail='SELECT + START PARA CANCELAR',rc=0):
    print(n,title,detail,flush=True)
    if os.getenv('DANI_PREP_STATUS'):
        p=Path(os.environ['DANI_PREP_STATUS'])
        tmp=p.with_suffix('.tmp')
        tmp.write_text(f"{n}\n{title}\n{detail}\n{rc}\n",encoding='utf8')
        os.replace(tmp,p)
def digest(p):
    h=hashlib.sha256()
    with p.open('rb') as f:
        for block in iter(lambda:f.read(1048576),b''):h.update(block)
    return h.hexdigest()
def valid(root,files):
    return all((root/n).is_file() and digest(root/n)==h for n,h in files.items())
def ready(root):
    try:
        r=json.loads((root/'game/.momodoramf-ready').read_text(encoding='utf8'))
        return r['id']==meta['id'] and 'momodoramf.apk' in r['files'] and 'lib/libunity.so' in r['files'] and all((root/'game'/n).stat().st_size==size for n,size in r['files'].items())
    except (OSError,ValueError,KeyError,TypeError):
        return False
def install(root):
    from convert import convert
    from stage import stage
    from pmunity import player
    if ready(root):return
    if (root/'game').exists():
        raise ValueError("Carpeta game no reconocida. Se conserva sin cambios.")
    original=root/'gamedata'
    src=next((f.parent.parent for f in original.rglob('globalgamemanagers') if f.parent.name=='MomodoraMoonlitFarewell_Data'),None)
    if not src:raise ValueError("Falta la carpeta MomodoraMoonlitFarewell_Data en gamedata.")
    work=root/'.momodoramf-work'
    if work.is_symlink():raise ValueError('Directorio temporal no valido')
    work.mkdir(exist_ok=True)
    if shutil.disk_usage(root).free + sum(f.stat().st_size for f in work.rglob('*') if f.is_file()) < (6<<30):
        raise OSError("Se requieren 6 GiB libres ademas de los originales.")
    report(2,'COMPROBANDO MOMODORA PC')
    for i,(name,h) in enumerate(meta['files'].items()):
        if not (src/name).is_file() or digest(src/name)!=h:raise ValueError('Falta o no coincide '+name)
        if i%24==0:report(2+int(i*11/len(meta['files'])),'COMPROBANDO MOMODORA')
    official=work/'player'
    if not valid(official,meta['player']):
        report(14,'DESCARGANDO UNITY ARMV7','MODULO OFICIAL DE UNITY')
        local=original/Path(meta['url']).name
        player.fetch(ver,str(official),installer=str(local) if local.is_file() else meta['url'])
        if not valid(official,meta['player']):raise ValueError("Unity incorrecto")
    data=src/'MomodoraMoonlitFarewell_Data'
    windows=os.name=='nt'
    hlsl=t/('windows/pmhlslcc.exe' if windows else 'pmhlslcc')
    steps={'shaders':(20,'CONVIRTIENDO SHADERS GLES3'),'textures':(43,'OPTIMIZANDO TEXTURAS ASTC'),'settings':(64,'AJUSTANDO GRAFICOS'),'quality':(66,'PERFIL R36S MAX')}
    convert(data,work,hlsl,4 if windows else 2,lambda n: report(*steps[n]))
    report(70,'ADAPTANDO EL MANDO Y MONO')
    if windows:dn=t/'windows/dotnet/dotnet.exe'
    else:
        dn=work/'dotnet/dotnet'
        if digest(t/'dotnet-runtime.tar.gz')!=meta['dotnet']:raise ValueError('Runtime .NET incorrecto')
        with tarfile.open(t/'dotnet-runtime.tar.gz') as tar:tar.extractall(dn.parent,filter='data')
    managed=work/'managed'
    managed.mkdir(exist_ok=True)
    shutil.copyfile(t/'managed/MoonPad.dll',managed/'MoonPad.dll')
    env=dict(os.environ,DOTNET_SYSTEM_GLOBALIZATION_INVARIANT='1',DOTNET_NOLOGO='1',DOTNET_CLI_HOME=str(work),DOTNET_CLI_TELEMETRY_OPTOUT='1')
    subprocess.run([str(dn),str(t/'managed/Patch.dll'),str(data/'Managed'),str(managed)],env=env,check=True)
    report(78,'CREANDO LOS DATOS LOCALES')
    out=stage(src,work,sorted(managed.glob('*.dll')))
    report(95,'VERIFICANDO DATOS')
    for key in ['lib/libunity.so','lib/libmonobdwgc-2.0.so','plugins.map','momodoramf.apk']:
        if not (out/key).is_file() or (out/key).stat().st_size==0: raise ValueError('Falta '+key)
    files={f.relative_to(out).as_posix():f.stat().st_size for f in out.rglob('*') if f.is_file() and f.name!='.momodoramf-ready'}
    (out/'.momodoramf-ready').write_text(json.dumps({'id':meta['id'],'files':files}),'utf8')
    os.replace(out,root/'game')
    if not ready(root):raise ValueError('Preparacion incompleta')
    if work.resolve().parent==root.resolve() and work.name=='.momodoramf-work' and not work.is_symlink():
        shutil.rmtree(work,ignore_errors=True)
if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('--root',type=Path,default=here)
    ap.add_argument('--check',action='store_true')
    arg=ap.parse_args()
    if arg.check:sys.exit(0 if ready(arg.root) else 1)
    try:
        install(arg.root.resolve())
        report(100,'MOMODORA LISTO','',1)
    except (Exception,SystemExit) as exc:
        report(0,'NO SE PUDO PREPARAR',str(exc)[0:85],-1)
        raise

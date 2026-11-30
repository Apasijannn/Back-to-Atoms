"""Copy only Unity's built-in TMP font essentials from its installed package archive."""
import glob
import pathlib
import tarfile

project = pathlib.Path(__file__).parent
package = glob.glob(str(project / 'Library/PackageCache/**/TMP Essential Resources.unitypackage'), recursive=True)[0]
needed = {
    'Assets/TextMesh Pro',
    'Assets/TextMesh Pro/Resources',
    'Assets/TextMesh Pro/Resources/Fonts & Materials',
    'Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset',
    'Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset',
    'Assets/TextMesh Pro/Resources/TMP Settings.asset',
    'Assets/TextMesh Pro/Resources/Style Sheets',
    'Assets/TextMesh Pro/Resources/Style Sheets/Default Style Sheet.asset',
    'Assets/TextMesh Pro/Resources/LineBreaking Leading Characters.txt',
    'Assets/TextMesh Pro/Resources/LineBreaking Following Characters.txt',
    'Assets/TextMesh Pro/Shaders',
    'Assets/TextMesh Pro/Shaders/TMP_SDF.shader',
    'Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile.shader',
    'Assets/TextMesh Pro/Shaders/TMPro.cginc',
    'Assets/TextMesh Pro/Shaders/TMPro_Properties.cginc',
    'Assets/TextMesh Pro/Shaders/SDFFunctions.hlsl',
    'Assets/TextMesh Pro/Fonts',
    'Assets/TextMesh Pro/Fonts/LiberationSans.ttf',
    'Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt',
}
with tarfile.open(package) as archive:
    for member in archive.getmembers():
        if not member.name.endswith('/pathname'):
            continue
        asset_path = archive.extractfile(member).read().decode().strip()
        if asset_path not in needed:
            continue
        folder = member.name.rsplit('/', 1)[0]
        target = project / asset_path
        if asset_path in {'Assets/TextMesh Pro', 'Assets/TextMesh Pro/Resources', 'Assets/TextMesh Pro/Resources/Fonts & Materials', 'Assets/TextMesh Pro/Resources/Style Sheets', 'Assets/TextMesh Pro/Shaders', 'Assets/TextMesh Pro/Fonts'}:
            target.mkdir(parents=True, exist_ok=True)
        else:
            target.parent.mkdir(parents=True, exist_ok=True)
            source = archive.extractfile(folder + '/asset')
            target.write_bytes(source.read())
        meta = archive.extractfile(folder + '/asset.meta')
        if meta:
            pathlib.Path(str(target) + '.meta').write_bytes(meta.read())

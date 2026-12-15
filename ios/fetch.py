"""Download only the iOS template and the official editor, then verify both."""
import hashlib
import os
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
import subprocess
import sys
import zipfile
import zlib

cache = Path(sys.argv[1])
cache.mkdir(parents=True, exist_ok=True)
base = "https://github.com/godotengine/godot-builds/releases/download/4.7.2-stable/Godot_v4.7.2-stable_mono_"
hashes = {
    "editor.zip": "8af3977b60d2c59802f7c8ff1914b3ca02a5e294f7381fc1104ee777e33cbbd8",
    "ios.zip": "d72d9a103baea67b5bd1247efa3f78aa985a55e3d6b1803fad7922632c0382a8",
}


def matches(path, name):
    if not path.is_file():
        return False
    digest = hashlib.sha256()
    with path.open('rb') as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b''):
            digest.update(block)
    return digest.hexdigest() == hashes[name]


def fetch(name):
    target = cache / name
    if matches(target, name):
        return
    temp = cache / (name + '.tmp')
    curl = ['curl', '-fsSL', '--retry', '3', '--max-time', '360', '-o', str(temp)]
    if name == "editor.zip":
        subprocess.run(curl + [base + 'macos.universal.zip'], check=True)
    else:
        # Compressed byte range for templates/ios.zip in this exact 4.7.2 Mono TPZ.
        # Fall back to reading the full archive if a mirror ignores Range.
        url = base + 'export_templates.tpz'
        try:
            subprocess.run(curl + ['--range', '448496468-653045354', url], check=True)
            if temp.stat().st_size == 204548887:
                temp.write_bytes(zlib.decompress(temp.read_bytes(), -15))
        except (subprocess.CalledProcessError, zlib.error):
            temp.unlink(missing_ok=True)
        if not matches(temp, name):
            if not temp.exists() or not zipfile.is_zipfile(temp):
                subprocess.run(curl + [url], check=True)
            with zipfile.ZipFile(temp) as archive:
                data = archive.read('templates/ios.zip')
            temp.write_bytes(data)
    if not matches(temp, name):
        raise ValueError(f"Checksum mismatch for {name}")
    os.replace(temp, target)


with ThreadPoolExecutor(2) as pool:
    list(pool.map(fetch, hashes))

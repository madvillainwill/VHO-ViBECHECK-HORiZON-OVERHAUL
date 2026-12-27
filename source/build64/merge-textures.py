import pathlib,json,zipfile,hashlib,shutil,collections
B=pathlib.Path('work/compression');R=pathlib.Path('work/side-space');base=json.loads((B/'adaptive/adaptive-meta.json').read_text());rdo=json.loads((R/'texture-meta-rdo.json').read_text());road={r['member']:r for r in json.loads((R/'road-meta.json').read_text())};trees={r['member']:r for r in json.loads((R/'tree-resample-selected.json').read_text())};rdos={r['member']:r for r in rdo['quality']};sha=lambda x:hashlib.sha256(x).hexdigest().upper();target=R/'candidate/Custom/Textures.zip';old_rdo=R/'rdo-Textures.zip';target.replace(old_rdo);rows=[]
with zipfile.ZipFile(B/'adaptive/Custom/Textures.zip') as z,zipfile.ZipFile(target,'w',zipfile.ZIP_STORED) as out:
 for r in base['quality']:
  n=r['member'];content=z.read(n);assert sha(content)==r['sha256'];chosen=dict(r,base_hash=r['sha256'],base_bytes=r['bytes'],side_profile='unchanged')
  if n in road and road[n]['side_profile']!='unchanged':chosen=road[n];content=(R/'road-candidates'/n).read_bytes()
  elif n in trees and trees[n]['side_profile']!='unchanged':chosen=trees[n];content=(R/'tree-resample'/n.replace('.','-')/'accepted.pb').read_bytes()
  elif n not in road and rdos[n]['side_profile']!='unchanged':chosen=rdos[n];content=(R/'texture-members'/n).read_bytes()
  assert sha(content)==chosen['sha256'] and len(content)==chosen['bytes'];out.writestr(zipfile.ZipInfo(n,(2026,12,27,0,0,0)),content);rows.append(chosen)
with zipfile.ZipFile(target) as z:assert len(z.namelist())==95 and z.testzip() is None
meta=json.loads((B/'adaptive/adaptive-meta.json').read_text());rel={r['member']:r for r in rows};meta['quality']=rows;meta['pack']['bytes']=target.stat().st_size;meta['pack']['sha256']=hashlib.file_digest(target.open('rb'),'sha256').hexdigest().upper();
for r in meta['pack']['rows']:
 r['bytes']=rel[r['member']]['bytes'];r['sha256']=rel[r['member']]['sha256']
changed=[r for r in rows if r['sha256']!=r['base_hash']];assert all(r['side_profile']=='unchanged' for r in rows if r['id'] in ('cherry62','bark62') or r['member']=='036.pb');meta['new_changes']=len(changed);meta['estimated_texture_saving_bytes']=sum(r.get('lzma_saving',0) for r in changed);(R/'final-texture-meta.json').write_text(json.dumps(meta,indent=2));
(R/'texture-aliases.tsv').write_text('\n'.join(f"{r['original_sha256']}\t{r['sha256']}\t{r['bytes']}" for r in changed),encoding='ascii');mapmeta=json.loads((R/'map-meta.json').read_text());(R/'map-target-aliases.tsv').write_text('\n'.join(f"{r['old_hash']}\t{r['hash']}\t{r['bytes']}" for r in mapmeta['rows'] if r['hash']!=r['old_hash']),encoding='ascii');
print('final texture profiles',collections.Counter(r['side_profile'] for r in rows));print('texture LZMA estimated saving',meta['estimated_texture_saving_bytes']);print('texture ZIP',meta['pack']['bytes'],meta['pack']['sha256']);print('map ZIP',mapmeta['bytes'],mapmeta['sha256']);print('map aliases',sum(r['hash']!=r['old_hash'] for r in mapmeta['rows']))

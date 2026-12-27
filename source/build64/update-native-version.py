import pathlib,struct,sys
u16=lambda d,o:struct.unpack_from('<H',d,o)[0]
u32=lambda d,o:struct.unpack_from('<I',d,o)[0]
for arg in sys.argv[1:]:
 p=pathlib.Path(arg); d=bytearray(p.read_bytes()); pe=u32(d,0x3c); assert d[pe:pe+4]==b'PE\0\0'; opt=pe+24; sections=pe+24+u16(d,pe+20); n=u16(d,pe+6); dirs=opt+(112 if u16(d,opt)==0x20b else 96); resource_rva,resource_size=struct.unpack_from('<II',d,dirs+2*8)
 def offset(rva):
  for i in range(n):
   o=sections+i*40; virtual,addr,size,raw=struct.unpack_from('<IIII',d,o+8)
   if addr<=rva<addr+max(virtual,size):return raw+rva-addr
  raise ValueError('RVA outside sections')
 base=offset(resource_rva)
 def entries(pos):
  name_count,id_count=struct.unpack_from('<HH',d,pos+12)
  return [struct.unpack_from('<II',d,pos+16+8*i) for i in range(name_count+id_count)]
 version=[target for name,target in entries(base) if name==16]; assert len(version)==1 and version[0]&0x80000000
 inner=base+(version[0]&0x7fffffff); blobs=[]
 for _,target in entries(inner):
  assert target&0x80000000; lang=base+(target&0x7fffffff)
  for _,leaf in entries(lang):
   assert not leaf&0x80000000; data_entry=base+leaf; rva,size=struct.unpack_from('<II',d,data_entry); blobs.append((offset(rva),size))
 assert len(blobs)==1
 pos,size=blobs[0]; data=bytearray(d[pos:pos+size]); marker=struct.pack('<I',0xFEEF04BD); assert data.count(marker)==1; o=data.index(marker)
 old_major_minor=(5<<16)|4; old_build_revision=(7<<16)|63; new_build_revision=(8<<16)|64
 assert u32(data,o+8)==old_major_minor and u32(data,o+12)==old_build_revision
 assert (u32(data,o+16),u32(data,o+20)) in ((0,0),(old_major_minor,old_build_revision))
 struct.pack_into('<I',data,o+12,new_build_revision)
 if u32(data,o+16):struct.pack_into('<I',data,o+20,new_build_revision)
 for a,b in [('5.4.7.63','5.4.8.64'),('v5.4.7 (beta)','v5.4.8 (beta)')]:
  old=a.encode('utf-16-le'); new=b.encode('utf-16-le'); assert 1<=data.count(old)<=4,(p,a,data.count(old));data=data.replace(old,new)
 assert len(data)==size;d[pos:pos+size]=data;p.write_bytes(d);print(p,'native version updated')





"""Independent scanner for the two real WPF renders. Run from AutoVoice."""
from pathlib import Path
from binascii import crc_hqx
from PIL import Image
import zxingcpp
import re, sys

root=Path(__file__).resolve().parent/(sys.argv[1] if len(sys.argv)>1 else 'v1.1')
def tlv(data):
    result={}
    while data:
        assert len(data)>=4 and data[:4].isdigit()
        tag,n=data[:2],int(data[2:4])
        assert tag not in result and 0<n<=len(data)-4
        result[tag]=data[4:4+n]
        data=data[4+n:]
    return result

code=(root/'pix.txt').read_text('ascii')
assert re.fullmatch(r'.+6304[0-9A-F]{4}',code)
assert crc_hqx(code[:-4].encode('ascii'),0xffff)==int(code[-4:],16)
tags=tlv(code)
assert list(tags)==['00','26','52','53','58','59','60','62','63']
assert tags['00']=='01' and tags['52']=='0000' and tags['53']=='986' and tags['58']=='BR'
assert tags['59']=='ALEXANDRE MARTINS FREITAS' and len(tags['59'])<=25
assert tags['60']=='ITURAMA' and len(tags['60'])<=15
assert '54' not in tags and tlv(tags['62'])=={'05':'***'}
assert tlv(tags['26'])=={'00':'br.gov.bcb.pix','01':'743f58d9-c739-4ca4-87e2-8f626b4c4ea1'}
print(f'PASS BR Code, {len(code)} bytes, CRC16={tags["63"]}, key, name, city, BRL, txid, no amount')
for lang in ('pt-BR','en-US'):
    picture=Image.open(root/f'{lang}-pix.png').convert('RGB')
    results=zxingcpp.read_barcodes(picture)
    assert len(results)==1 and results[0].format==zxingcpp.BarcodeFormat.QRCode
    assert results[0].bytes==code.encode('ascii')
    print(f'PASS {lang} QR in WPF render matches clipboard byte for byte')

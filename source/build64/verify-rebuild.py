"""Compare Authenticode-normalized PE bytes of signed and rebuilt installers."""
from pathlib import Path
import argparse
import hashlib
import struct

def normalized(path):
    data = bytearray(Path(path).read_bytes())
    pe = struct.unpack_from("<I", data, 0x3C)[0]
    assert data[pe:pe+4] == b"PE\0\0"
    opt = pe + 24
    directory = opt + (112 if struct.unpack_from("<H", data, opt)[0] == 0x20B else 96)
    certificate_offset, certificate_size = struct.unpack_from("<II", data, directory + 32)
    if certificate_offset:
        assert certificate_offset + certificate_size == len(data), "unexpected certificate table position"
        del data[certificate_offset:]
    data[directory+32:directory+40] = bytes(8)
    data[opt+64:opt+68] = bytes(4)
    return data

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("signed_exe")
    parser.add_argument("rebuilt_exe")
    args = parser.parse_args()
    signed, rebuilt = normalized(args.signed_exe), normalized(args.rebuilt_exe)
    print("Signed normalized SHA-256:", hashlib.sha256(signed).hexdigest())
    print("Rebuilt normalized SHA-256:", hashlib.sha256(rebuilt).hexdigest())
    if signed != rebuilt:
        raise SystemExit("The Authenticode-normalized PE bytes differ.")
    print("Exact match.")

if __name__ == "__main__":
    main()

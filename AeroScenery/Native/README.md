# Elevation tile compression

The built-in elevation converter writes Aerofly `.tth` files. The payload is an
LZHAM stream inside a tmcompress chunk, which is the layout FS4 elevation tiles use.
Compression uses `lzham_x64.dll`.

The built-in image converter writes `.ttc` files as an RFC 1950 zlib stream at
offset 0x100 (CMF/FLG `78 01`, raw DEFLATE, Adler-32). That path does not use LZHAM.

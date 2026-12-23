# Performance measurements

`TerraMap.Performance` measures the parts of TerraMap that run often. It uses [BenchmarkDotNet](https://benchmarkdotnet.org) and makes its own tiles, routes and locations, so the numbers show TerraMap and not a network or a server.

Run it on a machine that does nothing else:

```
dotnet run --project TerraMap.Performance -c Release -- --filter '*'
```

## Results on 23 December 2026

These are first numbers, not promises. The machine was a shared Linux server (Intel Xeon 2.30 GHz, 4 cores, .NET 11) that was also running tests, and each value comes from three short runs. Expect better numbers on a quiet machine. Nothing was measured on Windows, on a phone or in a browser.

### Tiles

| What | Time | Memory allocated |
| --- | ---: | ---: |
| Tile from the memory cache | 0.34 µs | 0.6 KB |
| Tile from the disk cache | 24 µs | 5.8 KB |
| Tile that isn't cached yet, without the time of the server | 1.9 ms | 8.6 KB |
| Offline region of 1,000 tiles, without the time of the server | 1.4 s | 7.0 MB |

Almost all of the time for a new tile goes to saving it on the disk, because every tile is its own transaction.

### Drawing with the raster renderer

A map of 1920 × 1080 pixels with circles as markers. A display with 60 frames a second leaves 16.7 ms for a frame.

| What | 100 markers | 1,000 markers | 10,000 markers |
| --- | ---: | ---: | ---: |
| Draw a frame | 2.1 ms | 4.4 ms | 27 ms |
| Drag the map and draw | 2.7 ms | 5.4 ms | 29 ms |
| Replace all markers and draw | 2.9 ms | 4.5 ms | 28 ms |
| Memory allocated for a frame | 62 KB | 491 KB | 4.7 MB |

With 10,000 markers in view the raster renderer can't keep up with 60 frames a second. Use MapLibre or Mapbox for that many, which draw on the graphics card. They weren't measured here.

### Navigation and geofences

| What | Time | Memory allocated |
| --- | ---: | ---: |
| Follow one GPS location on a route with 100 points | 3.4 µs | 4.1 KB |
| Follow one GPS location on a route with 10,000 points | 0.16 ms | 4.1 KB |
| Check a location against 100 round geofences | 4.8 µs | 0.9 KB |
| Check a location against 1,000 round geofences | 44 µs | 0.9 KB |

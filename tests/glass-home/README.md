# Glass HOME checks
Stage 5's HOME port checks: the board's logic (12 tools, 4 DO / 3 PLAY / 3 MAKE / 2 HER, every tool's
icon present in the icon port), then the ported `MainframeGlassHome` scene rendered by Skia `Glass2D`
and sampled against the Windows layout it came from - the card's cut corner and plate, cell rules,
the ALL chip's on-state, grid tile fills, the strip's bed, the OPEN cta, the kofi banner - plus 1x/2x
dimensions and byte-identical determinism.
Run headless:
```
dotnet run --project tests/glass-home/GlassHomeChecks.csproj -c Release
```
The same checks also run inside the full app smoke (`cross/Smoke.cs`). A visual copy of the scene:
```
dotnet run --project cross/Capri.Cross.csproj -c Release -- --glass-shot home /tmp/home.png
```

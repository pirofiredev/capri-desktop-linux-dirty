# Glass fixture checks
Renders the Stage 4 `GlassRendererFixture` with the Skia `Glass2D` renderer, encodes the PNG the
`--glass-shot` CLI writes, decodes it back and samples pixels to prove each Glass primitive drew
correctly: transparent margins, cut corners, evenodd holes, gradient blends, repeating stripes,
radial clamping, nested clips with opacity, inset, stroke and line edges, rotate and skew transforms,
blur falloff, image crops, every text face, 1x/2x parity and byte-identical determinism.
Run headless:
```
dotnet run --project tests/glass-fixture/GlassFixtureChecks.csproj -c Release
```
The same checks also run inside the full app smoke (`cross/Smoke.cs`). A visual copy of the scene:
```
dotnet run --project cross/Capri.Cross.csproj -c Release -- --glass-shot fixture /tmp/glass.png
```

# Clipper2 (vendored)

Polygon clipping and offsetting library by Angus Johnson, vendored as source (ADR 0010).

- Upstream: https://github.com/AngusJohnson/Clipper2, tag `Clipper2_2.0.1`, commit `21ebba05db8894f0c7217ad35ea518080f324946`.
- Library version: 2.0.0 (`CSharp/Clipper2Lib`). The nine `.cs` files are unmodified copies.
- License: Boost Software License 1.0, see `LICENSE.txt`.
- Compiled by Unity through `Clipper2.asmdef` (nullable enabled by `csc.rsp`) and by `Tools/Clipper2/Clipper2.csproj` for the model tools.
- Use only through `Urbanworks.Domain.PolygonOps`, which fixes the precision at 4 decimal places of the metre.

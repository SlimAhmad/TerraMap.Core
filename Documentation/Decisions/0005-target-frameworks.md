# Decision 5: Target .NET 11

- Status: accepted on 22 December 2026, when pull request 1 was merged
- Date: 22 December 2026

## Context

The brief says to verify .NET 10. Ahmad confirmed .NET 11 on 22 December 2026.

## Decision

- Every library targets `net11.0`. UI and binding packages add platform targets such as `net11.0-android` and `net11.0-ios`.
- No `netstandard` or older targets.
- Move to .NET 12 LTS after it ships.

## Compatibility checked

| Package | Latest version | Result |
| --- | --- | --- |
| `Maplibre.NativeFfi` 0.202612.5 | net10.0 | Usable from net11.0 by normal NuGet rules. Not run yet |
| Avalonia 12.2.2 | Built for .NET 10 | Usable from net11.0 by normal NuGet rules. Not run yet |
| .NET MAUI 11.0.20 | .NET 11 | Matches |
| Test packages used by EventHighway | | Restored, built and run on net11.0 in this repository |

## Consequences

- Apps on .NET 10 or older can't use TerraMap.
- .NET 11 has two years of support, so the move to .NET 12 has to happen before then.

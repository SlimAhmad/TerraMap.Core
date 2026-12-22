# Decision 1: Reuse GMap.NET code selectively

- Status: accepted on 22 December 2026, when pull request 1 was merged
- Date: 22 December 2026

## Context

The brief asks to audit GMap.NET and reuse it rather than rewrite blindly. The audit found sound map maths inside a design built on static singletons, with synchronous providers, a memory cache that fails on Linux, and one GPL-licensed file that several core classes use.

## Decision

- Don't fork GMap.NET and don't take it as a package dependency.
- Import only the Mercator projection, tile maths, distance, bearing and polyline code.
- Rebuild models, caching, tile loading and providers the Standard way.
- Never copy anything from `Internals/Threading`.

The full table is in [KeepOrReplace.md](../Audit/KeepOrReplace.md).

## Consequences

- TerraMap can stay MIT licensed and run on Linux.
- Provider work takes longer than a fork would, because nothing arrives ready-made.
- Fixes made later in GMap.NET don't reach TerraMap automatically.

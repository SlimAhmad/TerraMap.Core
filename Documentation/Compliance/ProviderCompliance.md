# Provider compliance

What each provider's terms ask for, what TerraMap does about it, and what your app must do. Terms change, so read the linked page before you release an app. This page isn't legal advice.

Checked on 22 and 23 December 2026, for TerraMap 0.1.0.

## OpenStreetMap tiles (`TerraMap.Providers.OpenStreetMap`)

Terms: [tile usage policy](https://operations.osmfoundation.org/policies/tiles/).

| The terms ask for | TerraMap | Your app |
| --- | --- | --- |
| A `User-Agent` that names the app | Doesn't start without one | Sets `UserAgent` to its own name and version |
| Visible credits | Shows them on the map | Doesn't cover them |
| Caching as the server says | Follows the expiry date of each tile | Sets `TileStorageFilePath` to keep tiles between runs |
| No bulk download, no offline use | Refuses to start with `IsOfflineDownloadAllowed` for `openstreetmap.org` | Uses its own server for offline maps |
| Light use only | - | Uses its own server or a paid one for real traffic |

If you point the provider at another server, that server's terms apply. Set `Attribution` to its credits.

The samples use the tiles of [OpenTopoMap](https://opentopomap.org) for the terrain style, with the credits "© OpenStreetMap contributors, © OpenTopoMap.org (CC-BY-SA)". We couldn't read its usage policy, so read it before your app uses the server.

## Nominatim (`TerraMap.Providers.Nominatim`)

Terms of the public server: [usage policy](https://operations.osmfoundation.org/policies/nominatim/). Your own server has no such limits, but its OpenStreetMap data still needs credits.

| The terms ask for | TerraMap | Your app |
| --- | --- | --- |
| At most one request a second | Doesn't limit requests | Limits them |
| A `User-Agent` that names the app | Doesn't start without one | Sets `UserAgent` to its own name and version |
| Results cached on your side | Doesn't cache them | Caches repeated searches |
| No search-as-you-type | - | Searches only when the user asks |
| No systematic searches | - | Doesn't search a grid or a whole list |

## OSRM, Valhalla and VROOM (`TerraMap.Providers.Osrm`, `TerraMap.Providers.Valhalla`, `TerraMap.Providers.Vroom`)

You run the servers, so there are no usage terms. Routes that are calculated from OpenStreetMap data need the credit "© OpenStreetMap contributors" where you show them. The providers report the credit in the `Attribution` of their capabilities.

## Mapbox (`TerraMap.Providers.Mapbox`, `TerraMap.Blazor`, `TerraMap.Bindings.Mapbox.Android`, `TerraMap.Providers.Mapbox.Android`)

Terms: [Mapbox product terms](https://www.mapbox.com/legal/service-terms), dated 20 October 2026 when we read them. Sections are in brackets.

| The terms ask for | TerraMap | Your app |
| --- | --- | --- |
| Mobile apps use only the mobile SDKs (2.9.1) | `TerraMap.Providers.Mapbox.Android` uses them on Android. The HTTP provider can't tell where it runs | Uses that package, and not the providers of `TerraMap.Providers.Mapbox` or the web renderer, in a mobile app |
| No caching or bulk download by default (1.9) | Doesn't store tiles on disk unless you set `IsPersistentCachingAllowed`, and never downloads regions | Sets it only if its agreement allows it |
| Navigation results aren't stored (2.10.1) | Doesn't store routes, stop orders, travel times or matched roads | Doesn't store them either |
| Temporary search results aren't stored (2.7.2, 2.7.3) | Doesn't store them | Doesn't store them either |
| Logo and credits stay visible (1.4) | Shows them | Doesn't cover them |
| Web SDK isn't changed (2.14) | The browser downloads it from Mapbox, unchanged | Doesn't block its requests to Mapbox |
| Vehicle use needs another licence (1.2.2) | - | Gets it from Mapbox |

- TerraMap's packages don't contain any Mapbox SDK. Your build or the browser downloads it, and Mapbox's terms apply to it.
- Travel-time tables through the Android SDK are switched off until Mapbox confirms in writing that they're allowed.
- Mapbox's SDKs send usage data to Mapbox. Tell your users about it.

## MapLibre (`TerraMap.Rendering.MapLibre`, `TerraMap.Blazor`)

MapLibre is open source and has no usage terms. Its notices are in [THIRD-PARTY-NOTICES](../../THIRD-PARTY-NOTICES). The styles and tiles that you load have terms of their own.

The samples use the light and dark styles of [OpenFreeMap](https://openfreemap.org). Its [documentation](https://github.com/hyperknot/openfreemap#readme) says that the public server is free, needs no key and has no limit on requests. It asks for credits, which MapLibre shows by itself.

## Keys and personal data

- Read tokens from environment variables or a secret store. Never put them in code, `appsettings.json` or a repository.
- The browser can read the Mapbox token of a Blazor app. Use a public token (`pk.`) that is limited to your website.
- TerraMap sends coordinates and searches only to the providers that you set, and sends no usage data itself.
- Locations of people are personal data. TerraMap keeps running trips in memory only, and doesn't store locations.
- With `LoggerFactory` set, logs can contain error details from providers. Check them before you share them.

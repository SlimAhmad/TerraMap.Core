# TerraMap.Providers.LocationFeed

Location providers that your app feeds.

Pass each location of the device to `LocationFeedProvider.AddLocationAsync`, whether it comes from a phone, a GPS receiver or a file.

To follow many vehicles, pass the locations of all of them to `VehicleLocationFeedProvider.AddVehicleLocationsAsync`. It keeps the newest one of each vehicle.

TerraMap is a .NET mapping engine that works with any map provider. Read the [documentation](https://github.com/SlimAhmad/TerraMap.Core#readme) and the [notices of the code that it includes](https://github.com/SlimAhmad/TerraMap.Core/blob/main/THIRD-PARTY-NOTICES).

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Com.Mapbox.Bindgen;
using Com.Mapbox.Common.Location;
using TerraMap.Providers.Mapbox.Android.Models.Configurations;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed class LocationFeedFactory : Java.Lang.Object, IDeviceLocationProviderFactory
    {
        private readonly MapboxAndroidConfiguration mapboxAndroidConfiguration;

        public LocationFeedFactory(MapboxAndroidConfiguration mapboxAndroidConfiguration) =>
            this.mapboxAndroidConfiguration = mapboxAndroidConfiguration;

        public Expected Build(LocationProviderRequest p0) =>
            ExpectedFactory.CreateValue(new LocationFeed(this.mapboxAndroidConfiguration));
    }
}

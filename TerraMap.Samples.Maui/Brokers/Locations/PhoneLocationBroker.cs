// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using TerraMap.Abstractions.Geometries;
using TerraMap.Samples.Avalonia.Brokers.Locations;
using Location = TerraMap.Abstractions.Locations.Location;

namespace TerraMap.Samples.Maui.Brokers.Locations
{
    /// <summary>
    /// Passes on the locations of the phone, while the app is on the screen.
    /// </summary>
    public class PhoneLocationBroker : ILocationBroker
    {
        private const double DefaultAccuracyInMeters = 10;
        private static readonly TimeSpan locationInterval = TimeSpan.FromSeconds(1);

        public event EventHandler<Location> LocationChanged;

        public async ValueTask StartListeningAsync()
        {
            PermissionStatus permissionStatus =
                await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (permissionStatus is not PermissionStatus.Granted)
            {
                throw new PermissionException("Allow the app to use your location, or search for a start.");
            }

            Geolocation.Default.LocationChanged += OnLocationChanged;

            await Geolocation.Default.StartListeningForegroundAsync(
                new GeolocationListeningRequest(GeolocationAccuracy.Best, locationInterval));
        }

        private void OnLocationChanged(object sender, GeolocationLocationChangedEventArgs eventArgs)
        {
            LocationChanged?.Invoke(this, new Location
            {
                Coordinate = new Coordinate
                {
                    Latitude = eventArgs.Location.Latitude,
                    Longitude = eventArgs.Location.Longitude
                },
                RecordedAt = eventArgs.Location.Timestamp,
                AccuracyInMeters = eventArgs.Location.Accuracy ?? DefaultAccuracyInMeters
            });
        }
    }
}

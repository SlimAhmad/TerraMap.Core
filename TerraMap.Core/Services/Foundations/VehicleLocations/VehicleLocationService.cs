// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.VehicleLocations;

namespace TerraMap.Core.Services.Foundations.VehicleLocations
{
    internal partial class VehicleLocationService : IVehicleLocationService
    {
        private readonly IVehicleLocationBroker vehicleLocationBroker;
        private readonly ILoggingBroker loggingBroker;

        public VehicleLocationService(IVehicleLocationBroker vehicleLocationBroker, ILoggingBroker loggingBroker)
        {
            this.vehicleLocationBroker = vehicleLocationBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<VehicleLocationUpdate> RetrieveVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRouteMatrices
{
    internal partial class OsrmRouteMatrixService : IOsrmRouteMatrixService
    {
        private readonly IOsrmBroker osrmBroker;
        private readonly ILoggingBroker loggingBroker;

        public OsrmRouteMatrixService(IOsrmBroker osrmBroker, ILoggingBroker loggingBroker)
        {
            this.osrmBroker = osrmBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}

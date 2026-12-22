// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;
using TerraMap.Core.Clients.Capabilities;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Views.Brokers.Loggings;
using TerraMap.Views.Models.Views.MapViews;

namespace TerraMap.Views.Services.Views.MapViews
{
    internal partial class MapViewService : IMapViewService
    {
        private const double MaximumLayerZoom = 24;
        private readonly ICapabilityClient capabilityClient;
        private readonly ILoggingBroker loggingBroker;

        public MapViewService(ICapabilityClient capabilityClient, ILoggingBroker loggingBroker)
        {
            this.capabilityClient = capabilityClient;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<MapView> RetrieveMapViewAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}

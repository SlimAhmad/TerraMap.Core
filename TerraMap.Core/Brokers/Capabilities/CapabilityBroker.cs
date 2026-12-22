// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Core.Brokers.Capabilities
{
    internal class CapabilityBroker : ICapabilityBroker
    {
        private readonly ITileProvider tileProvider;

        public CapabilityBroker(ITileProvider tileProvider = null) =>
            this.tileProvider = tileProvider;

        public async ValueTask<MapCapabilities> GetMapCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return new MapCapabilities
            {
                TileProviderName = this.tileProvider?.Name,
                Tiles = this.tileProvider?.Capabilities
            };
        }
    }
}

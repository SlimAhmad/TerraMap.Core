// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.Tiles;

namespace TerraMap.Core.Services.Foundations.Tiles
{
    internal partial class TileService : ITileService
    {
        private readonly ITileBroker tileBroker;
        private readonly ILoggingBroker loggingBroker;

        public TileService(ITileBroker tileBroker, ILoggingBroker loggingBroker)
        {
            this.tileBroker = tileBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<TileCapabilities> RetrieveTileCapabilitiesAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            TileCapabilities tileCapabilities =
                await this.tileBroker.GetTileCapabilitiesAsync(cancellationToken);

            ValidateTileProviderIsRegistered(tileCapabilities);

            return tileCapabilities;
        }, cancellationToken);

        public ValueTask<Tile> RetrieveTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTileCoordinateOnRetrieve(tileCoordinate);

            TileCapabilities tileCapabilities =
                await this.tileBroker.GetTileCapabilitiesAsync(cancellationToken);

            ValidateTileProviderIsRegistered(tileCapabilities);
            ValidateTileZoomIsSupported(tileCoordinate, tileCapabilities);
            Tile maybeTile = await this.tileBroker.GetTileAsync(tileCoordinate, cancellationToken);
            ValidateTileExists(maybeTile, tileCoordinate);

            return maybeTile;
        }, cancellationToken);
    }
}

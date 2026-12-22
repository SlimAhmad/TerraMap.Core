// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Services.Foundations.Tiles;

namespace TerraMap.Core.Clients.Tiles
{
    internal class TileClient : ITileClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public TileClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public async ValueTask<Tile> RetrieveTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            ITileService tileService =
                serviceScope.ServiceProvider.GetRequiredService<ITileService>();

            return await tileService.RetrieveTileAsync(tileCoordinate, cancellationToken);
        }
    }
}

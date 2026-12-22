// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net.Http;
using System.Threading.Tasks;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Core.Tests.Acceptance.Providers;

namespace TerraMap.Core.Tests.Acceptance.Brokers
{
    public partial class ClientBroker : IAsyncDisposable
    {
        private readonly HttpClient httpClient;
        private readonly ITerraMapClient terraMapClient;

        public ClientBroker(string tileServerUrl, TimeSpan timeout, string tileStorageFilePath = null)
        {
            this.httpClient = new HttpClient
            {
                BaseAddress = new Uri(tileServerUrl),
                Timeout = timeout
            };

            var terraMapConfiguration = new TerraMapConfiguration
            {
                TileProvider = new HttpTileProvider(this.httpClient),
                TileStorageFilePath = tileStorageFilePath
            };

            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.httpClient.Dispose();
        }
    }
}

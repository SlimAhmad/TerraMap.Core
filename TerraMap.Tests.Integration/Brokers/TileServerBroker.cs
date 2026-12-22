// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;

namespace TerraMap.Tests.Integration.Brokers
{
    /// <summary>
    /// Runs the tile server in a container for all tests of the collection.
    /// </summary>
    public sealed class TileServerBroker : IAsyncLifetime
    {
        private const string ResourceName = "tileserver";
        private static readonly TimeSpan startTimeout = TimeSpan.FromMinutes(3);
        private readonly DirectoryInfo tileFolder = Directory.CreateTempSubdirectory("terramap-tiles-");
        private DistributedApplication application;

        public string TileUrlTemplate { get; private set; }

        public async ValueTask InitializeAsync()
        {
            TileFileBroker.CreateTileFile(Path.Combine(this.tileFolder.FullName, "tiles.mbtiles"));
            LetContainerReadTiles();
            using var tokenSource = new CancellationTokenSource(startTimeout);

            IDistributedApplicationTestingBuilder builder =
                await DistributedApplicationTestingBuilder.CreateAsync<Projects.TerraMap_Tests_Integration_AppHost>(
                    [$"--TileDataPath={this.tileFolder.FullName}"],
                    tokenSource.Token);

            this.application = await builder.BuildAsync(tokenSource.Token);
            await this.application.StartAsync(tokenSource.Token);
            await WaitUntilHealthyAsync(tokenSource.Token);
            Uri endpoint = this.application.GetEndpoint(ResourceName, endpointName: "http");
            TileUrlTemplate = endpoint.AbsoluteUri.TrimEnd('/') + "/data/tiles/{z}/{x}/{y}.png";
        }

        public async ValueTask StopAsync(CancellationToken cancellationToken)
        {
            await ExecuteCommandAsync(KnownResourceCommands.StopCommand, cancellationToken);

            await this.application.ResourceNotifications.WaitForResourceAsync(
                ResourceName,
                KnownResourceStates.TerminalStates,
                cancellationToken);
        }

        public async ValueTask StartAsync(CancellationToken cancellationToken)
        {
            await ExecuteCommandAsync(KnownResourceCommands.StartCommand, cancellationToken);
            await WaitUntilHealthyAsync(cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            if (this.application is not null)
            {
                await this.application.DisposeAsync();
            }

            this.tileFolder.Delete(recursive: true);
        }

        private void LetContainerReadTiles()
        {
            if (!OperatingSystem.IsWindows())
            {
                this.tileFolder.UnixFileMode |= UnixFileMode.OtherRead | UnixFileMode.OtherExecute;
            }
        }

        private async ValueTask WaitUntilHealthyAsync(CancellationToken cancellationToken) =>
            await this.application.ResourceNotifications.WaitForResourceHealthyAsync(ResourceName, cancellationToken);

        private async ValueTask ExecuteCommandAsync(string commandName, CancellationToken cancellationToken)
        {
            ExecuteCommandResult result = await this.application.ResourceCommands.ExecuteCommandAsync(
                ResourceName,
                commandName,
                cancellationToken);

            Assert.True(result.Success, $"The command {commandName} failed.");
        }
    }
}

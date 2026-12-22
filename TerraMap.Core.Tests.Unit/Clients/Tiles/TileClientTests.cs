// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Clients.Tiles;
using TerraMap.Core.Models.Services.Orchestrations.Tiles.Exceptions;
using TerraMap.Core.Services.Orchestrations.Tiles;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Tiles
{
    public partial class TileClientTests
    {
        private readonly Mock<ITileOrchestrationService> tileOrchestrationServiceMock;
        private readonly ITileClient tileClient;

        public TileClientTests()
        {
            this.tileOrchestrationServiceMock = new Mock<ITileOrchestrationService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.tileOrchestrationServiceMock.Object)
                    .BuildServiceProvider();

            this.tileClient = new TileClient(serviceProvider);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new TileOrchestrationValidationException(GetRandomString(), innerException),
                new TileOrchestrationDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new TileOrchestrationDependencyException(GetRandomString(), innerException),
                new TileOrchestrationServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Tile CreateRandomTile()
        {
            var filler = new Filler<Tile>();

            filler.Setup()
                .OnProperty(tile => tile.ExpiresDate).Use(DateTimeOffset.UtcNow);

            return filler.Create();
        }
    }
}

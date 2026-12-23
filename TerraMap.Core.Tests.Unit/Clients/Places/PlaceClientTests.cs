// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.Places;
using TerraMap.Core.Services.Orchestrations.Places;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Places
{
    public partial class PlaceClientTests
    {
        private readonly Mock<IPlaceOrchestrationService> placeOrchestrationServiceMock;
        private readonly IPlaceClient placeClient;

        public PlaceClientTests()
        {
            this.placeOrchestrationServiceMock = new Mock<IPlaceOrchestrationService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.placeOrchestrationServiceMock.Object)
                    .BuildServiceProvider();

            this.placeClient = new PlaceClient(serviceProvider);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

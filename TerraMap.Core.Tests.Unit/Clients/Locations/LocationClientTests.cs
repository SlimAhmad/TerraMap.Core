// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.Locations;
using TerraMap.Core.Services.Processings.Locations;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Locations
{
    public partial class LocationClientTests
    {
        private readonly Mock<ILocationProcessingService> locationProcessingServiceMock;
        private readonly ILocationClient locationClient;

        public LocationClientTests()
        {
            this.locationProcessingServiceMock = new Mock<ILocationProcessingService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.locationProcessingServiceMock.Object)
                    .BuildServiceProvider();

            this.locationClient = new LocationClient(serviceProvider);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

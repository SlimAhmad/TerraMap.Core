// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.Geofences;
using TerraMap.Core.Services.Processings.Geofences;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Geofences
{
    public partial class GeofenceClientTests
    {
        private readonly Mock<IGeofenceProcessingService> geofenceProcessingServiceMock;
        private readonly IGeofenceClient geofenceClient;

        public GeofenceClientTests()
        {
            this.geofenceProcessingServiceMock = new Mock<IGeofenceProcessingService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.geofenceProcessingServiceMock.Object)
                    .BuildServiceProvider();

            this.geofenceClient = new GeofenceClient(serviceProvider);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

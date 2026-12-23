// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Core.Clients.GeofenceAlerts;
using TerraMap.Core.Services.Processings.GeofenceAlerts;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.GeofenceAlerts
{
    public partial class GeofenceAlertClientTests
    {
        private readonly Mock<IGeofenceAlertProcessingService> geofenceAlertProcessingServiceMock;
        private readonly IGeofenceAlertClient geofenceAlertClient;

        public GeofenceAlertClientTests()
        {
            this.geofenceAlertProcessingServiceMock = new Mock<IGeofenceAlertProcessingService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.geofenceAlertProcessingServiceMock.Object)
                    .BuildServiceProvider();

            this.geofenceAlertClient = new GeofenceAlertClient(serviceProvider);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static GeofenceAlertRequest CreateRandomGeofenceAlertRequest() =>
            new GeofenceAlertRequest { LeaveMarginInMeters = new IntRange(min: 2, max: 10).GetValue() };
    }
}

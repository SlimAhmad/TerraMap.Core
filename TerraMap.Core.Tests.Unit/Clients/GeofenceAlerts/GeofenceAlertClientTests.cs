// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Core.Clients.GeofenceAlerts;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;
using TerraMap.Core.Services.Processings.GeofenceAlerts;
using Tynamix.ObjectFiller;
using Xeptions;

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

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new GeofenceAlertProcessingValidationException(GetRandomString(), innerException),
                new GeofenceAlertProcessingDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new GeofenceAlertProcessingDependencyException(GetRandomString(), innerException),
                new GeofenceAlertProcessingServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static GeofenceAlertRequest CreateRandomGeofenceAlertRequest() =>
            new GeofenceAlertRequest { LeaveMarginInMeters = new IntRange(min: 2, max: 10).GetValue() };
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Core.Brokers.GeofencePresences;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;
using TerraMap.Core.Services.Foundations.GeofencePresences;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.GeofencePresences
{
    public partial class GeofencePresenceServiceTests
    {
        private readonly Mock<IGeofencePresenceBroker> geofencePresenceBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IGeofencePresenceService geofencePresenceService;

        public GeofencePresenceServiceTests()
        {
            this.geofencePresenceBrokerMock = new Mock<IGeofencePresenceBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.geofencePresenceService = new GeofencePresenceService(
                geofencePresenceBroker: this.geofencePresenceBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static GeofencePresence CreateRandomGeofencePresence() =>
            CreateRandomGeofencePresence(vehicleId: GetRandomString());

        private static GeofencePresence CreateRandomGeofencePresence(string vehicleId)
        {
            return new GeofencePresence
            {
                VehicleId = vehicleId,
                RecordedAt = DateTimeOffset.UtcNow,
                GeofenceIds = [GetRandomString(), GetRandomString()]
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.geofencePresenceBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}

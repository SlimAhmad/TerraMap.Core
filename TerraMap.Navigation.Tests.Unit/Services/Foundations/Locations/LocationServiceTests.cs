// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Navigation.Brokers.Locations;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Services.Foundations.Locations;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Locations
{
    public partial class LocationServiceTests
    {
        private readonly Mock<ILocationBroker> locationBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ILocationService locationService;

        public LocationServiceTests()
        {
            this.locationBrokerMock = new Mock<ILocationBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.locationService = new LocationService(
                locationBroker: this.locationBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakeLocationProviderDependencyException(GetRandomString()),
                new FakeLocationProviderServiceException(GetRandomString())
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static LocationRequest CreateRandomLocationRequest() =>
            new LocationRequest { RecordedAfter = DateTimeOffset.UtcNow, MaximumErrorInMeters = 50 };

        private static LocationCapabilities CreateLocationCapabilities() =>
            new LocationCapabilities { IsHeadingSupported = true, IsSpeedSupported = true };

        private static Location CreateRandomLocation()
        {
            return new Location
            {
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                RecordedAt = DateTimeOffset.UtcNow,
                AccuracyInMeters = 5
            };
        }

        private void SetupCapabilities(LocationCapabilities locationCapabilities)
        {
            this.locationBrokerMock.Setup(broker =>
                broker.GetLocationCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(locationCapabilities);
        }

        private void VerifyCapabilitiesCall()
        {
            this.locationBrokerMock.Verify(broker =>
                broker.GetLocationCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.locationBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}

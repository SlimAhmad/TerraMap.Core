// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.Locations.Exceptions;
using TerraMap.Core.Services.Foundations.Locations;
using TerraMap.Core.Services.Processings.Locations;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.Locations
{
    public partial class LocationProcessingServiceTests
    {
        private readonly Mock<ILocationService> locationServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ILocationProcessingService locationProcessingService;

        public LocationProcessingServiceTests()
        {
            this.locationServiceMock = new Mock<ILocationService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.locationProcessingService = new LocationProcessingService(
                locationService: this.locationServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new LocationValidationException(GetRandomString(), innerException),
                new LocationDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new LocationDependencyException(GetRandomString(), innerException),
                new LocationServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static LocationRequest CreateRandomLocationRequest() =>
            new Filler<LocationRequest>().WithDates().Create();

        private static Location CreateLocation(DateTimeOffset recordedAt, double? accuracyInMeters)
        {
            return new Location
            {
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                RecordedAt = recordedAt,
                AccuracyInMeters = accuracyInMeters
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.locationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Providers.LocationFeed.Brokers.LocationFeeds;
using TerraMap.Providers.LocationFeed.Brokers.Loggings;
using TerraMap.Providers.LocationFeed.Models.Brokers.LocationFeeds;
using TerraMap.Providers.LocationFeed.Services.Foundations.LocationFeeds;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Tests.Unit.Services.Foundations.LocationFeeds
{
    public partial class LocationFeedServiceTests
    {
        private readonly Mock<ILocationFeedBroker> locationFeedBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ILocationFeedService locationFeedService;

        public LocationFeedServiceTests()
        {
            this.locationFeedBrokerMock = new Mock<ILocationFeedBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.locationFeedService = new LocationFeedService(
                locationFeedBroker: this.locationFeedBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Location CreateLocation(DateTimeOffset recordedAt)
        {
            return new Location
            {
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                RecordedAt = recordedAt
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.locationFeedBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}

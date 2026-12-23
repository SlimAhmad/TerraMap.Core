// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Brokers.TripStorages;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Services.Foundations.Trips;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Trips
{
    public partial class TripServiceTests
    {
        private readonly Mock<ITripStorageBroker> tripStorageBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ITripService tripService;

        public TripServiceTests()
        {
            this.tripStorageBrokerMock = new Mock<ITripStorageBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.tripService = new TripService(
                tripStorageBroker: this.tripStorageBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Trip CreateRandomTrip()
        {
            var path = new LineString();

            path.Coordinates =
            [
                new Coordinate { Latitude = 6.4, Longitude = 3.3 },
                new Coordinate { Latitude = 6.5, Longitude = 3.4 }
            ];

            var route = new Route();
            route.Path = path;

            return new Trip
            {
                Id = Guid.NewGuid(),
                Route = route,
                StartedDate = DateTimeOffset.UtcNow
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.tripStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Brokers.DateTimes;
using TerraMap.Markers.Brokers.Geometries;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.MarkerMovements;
using TerraMap.Markers.Services.Foundations.MarkerMovements;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerMovements
{
    public partial class MarkerMovementServiceTests
    {
        private static readonly DateTimeOffset currentDate = new DateTimeOffset(2026, 12, 23, 9, 0, 0, TimeSpan.Zero);
        private static readonly TimeSpan movementDuration = TimeSpan.FromSeconds(2);
        private readonly Mock<IMarkerMovementBroker> markerMovementBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMarkerMovementService markerMovementService;

        public MarkerMovementServiceTests()
        {
            this.markerMovementBrokerMock = new Mock<IMarkerMovementBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.markerMovementService = new MarkerMovementService(
                markerMovementBroker: this.markerMovementBrokerMock.Object,
                geometryBroker: new GeometryBroker(),
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static Coordinate CreateCoordinate(double latitude, double longitude) =>
            new Coordinate { Latitude = latitude, Longitude = longitude };

        private void SetupCurrentDate(DateTimeOffset date)
        {
            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(date);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static double GetRandomNumber() =>
            new IntRange(min: 2, max: 80).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static MarkerAnnotation CreateRandomMarker()
        {
            return new MarkerAnnotation
            {
                Id = GetRandomString(),

                Coordinate = new Coordinate
                {
                    Latitude = GetRandomNumber(),
                    Longitude = GetRandomNumber()
                },

                ImageId = GetRandomString(),
                Rotation = GetRandomNumber()
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.markerMovementBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}

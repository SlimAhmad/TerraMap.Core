// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.FleetPlans;
using TerraMap.Core.Services.Foundations.FleetPlans;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.FleetPlans
{
    public partial class FleetPlanServiceTests
    {
        private readonly Mock<IFleetPlanBroker> fleetPlanBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IFleetPlanService fleetPlanService;

        public FleetPlanServiceTests()
        {
            this.fleetPlanBrokerMock = new Mock<IFleetPlanBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.fleetPlanService = new FleetPlanService(
                fleetPlanBroker: this.fleetPlanBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakeFleetPlanProviderDependencyException(GetRandomString()),
                new FakeFleetPlanProviderServiceException(GetRandomString())
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static double GetRandomDegrees() =>
            new DoubleRange(minValue: -80, maxValue: 80).GetValue();

        private static Coordinate CreateRandomCoordinate() =>
            new Coordinate { Latitude = GetRandomDegrees(), Longitude = GetRandomDegrees() };

        private static FleetPlanRequest CreateRandomFleetPlanRequest()
        {
            return new FleetPlanRequest
            {
                Vehicles = [CreateRandomFleetVehicle()],
                Jobs = [CreateRandomFleetJob(), CreateRandomFleetJob()]
            };
        }

        private static FleetVehicle CreateRandomFleetVehicle()
        {
            return new FleetVehicle
            {
                Id = Guid.NewGuid().ToString(),
                Start = CreateRandomCoordinate(),
                End = CreateRandomCoordinate(),
                Profile = RouteProfile.Driving,
                WorkingHours = CreateRandomTimeWindow(),
                Capacities = [GetRandomNumber(), GetRandomNumber()],
                Skills = [GetRandomString()],
                MaximumStopCount = GetRandomNumber()
            };
        }

        private static FleetJob CreateRandomFleetJob()
        {
            return new FleetJob
            {
                Id = Guid.NewGuid().ToString(),
                Pickup = CreateRandomFleetStop(),
                Delivery = CreateRandomFleetStop(),
                Amounts = [GetRandomNumber(), GetRandomNumber()],
                Skills = [GetRandomString()],
                Priority = GetRandomNumber()
            };
        }

        private static FleetStop CreateRandomFleetStop()
        {
            return new FleetStop
            {
                Location = CreateRandomCoordinate(),
                ServiceDuration = TimeSpan.FromMinutes(GetRandomNumber()),
                TimeWindows = [CreateRandomTimeWindow()]
            };
        }

        private static TimeWindow CreateRandomTimeWindow()
        {
            DateTimeOffset start = DateTimeOffset.UnixEpoch.AddHours(GetRandomNumber());

            return new TimeWindow { Start = start, End = start.AddHours(GetRandomNumber()) };
        }

        private static FleetBreak CreateFleetBreak(double hours, params TimeWindow[] timeWindows)
        {
            return new FleetBreak
            {
                Duration = TimeSpan.FromHours(hours),
                TimeWindows = timeWindows is [] ? null : [.. timeWindows]
            };
        }

        private static FleetPlanCapabilities CreateFleetPlanCapabilities()
        {
            return new FleetPlanCapabilities
            {
                Profiles = [RouteProfile.Driving],
                MaximumVehicleCount = 1,
                MaximumJobCount = 2
            };
        }

        private static FleetPlan CreateRandomFleetPlan() =>
            new Filler<FleetPlan>().WithDates().Create();

        private void SetupCapabilities(FleetPlanCapabilities fleetPlanCapabilities)
        {
            this.fleetPlanBrokerMock.Setup(broker =>
                broker.GetFleetPlanCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(fleetPlanCapabilities);
        }

        private void VerifyCapabilitiesCall()
        {
            this.fleetPlanBrokerMock.Verify(broker =>
                broker.GetFleetPlanCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.fleetPlanBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}

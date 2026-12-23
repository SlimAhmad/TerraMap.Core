// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using System.Threading;
using Moq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Routes.Exceptions;
using TerraMap.Core.Services.Foundations.FleetPlans;
using TerraMap.Core.Services.Foundations.RouteMatrices;
using TerraMap.Core.Services.Foundations.Routes;
using TerraMap.Core.Services.Orchestrations.FleetPlans;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.FleetPlans
{
    public partial class FleetPlanOrchestrationServiceTests
    {
        private readonly Mock<IFleetPlanService> fleetPlanServiceMock;
        private readonly Mock<IRouteMatrixService> routeMatrixServiceMock;
        private readonly Mock<IRouteService> routeServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IFleetPlanOrchestrationService fleetPlanOrchestrationService;

        public FleetPlanOrchestrationServiceTests()
        {
            this.fleetPlanServiceMock = new Mock<IFleetPlanService>();
            this.routeMatrixServiceMock = new Mock<IRouteMatrixService>();
            this.routeServiceMock = new Mock<IRouteService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.fleetPlanOrchestrationService = new FleetPlanOrchestrationService(
                fleetPlanService: this.fleetPlanServiceMock.Object,
                routeMatrixService: this.routeMatrixServiceMock.Object,
                routeService: this.routeServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            Xeption innerException = CreateInnerException();

            return new TheoryData<Xeption>
            {
                new FleetPlanValidationException(GetRandomString(), innerException),
                new FleetPlanDependencyValidationException(GetRandomString(), innerException),
                new RouteMatrixValidationException(GetRandomString(), innerException),
                new RouteMatrixDependencyValidationException(GetRandomString(), innerException),
                new RouteValidationException(GetRandomString(), innerException),
                new RouteDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            Xeption innerException = CreateInnerException();

            return new TheoryData<Xeption>
            {
                new FleetPlanDependencyException(GetRandomString(), innerException),
                new FleetPlanServiceException(GetRandomString(), innerException),
                new RouteMatrixDependencyException(GetRandomString(), innerException),
                new RouteMatrixServiceException(GetRandomString(), innerException),
                new RouteDependencyException(GetRandomString(), innerException),
                new RouteServiceException(GetRandomString(), innerException)
            };
        }

        private static Xeption CreateInnerException()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return innerException;
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<T, bool>> SameAs<T>(T expected) =>
            actual => IsSame(actual, expected);

        private static bool IsSame<T>(T actual, T expected) =>
            JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private static Coordinate CreateCoordinate(double longitude) =>
            new Coordinate { Latitude = 6.5, Longitude = longitude };

        private static FleetPlanRequest CreateFleetPlanRequest()
        {
            return new FleetPlanRequest
            {
                Vehicles =
                [
                    new FleetVehicle
                    {
                        Id = "van",
                        Start = CreateCoordinate(longitude: 0),
                        End = CreateCoordinate(longitude: 0),
                        Profile = RouteProfile.Driving,
                        WorkingHours = new TimeWindow(),
                        Breaks = [new FleetBreak()],
                        Capacities = [5],
                        Skills = ["cold"],
                        MaximumStopCount = 7
                    }
                ],

                Jobs =
                [
                    new FleetJob
                    {
                        Id = "parcel",
                        Delivery = new FleetStop { Location = CreateCoordinate(longitude: 1) }
                    },
                    new FleetJob
                    {
                        Id = "errand",
                        Pickup = new FleetStop { Location = CreateCoordinate(longitude: 1) },
                        Delivery = new FleetStop { Location = CreateCoordinate(longitude: 2) }
                    }
                ]
            };
        }

        private static FleetVehicle CreateTruck(string id, double heightInMeters)
        {
            return new FleetVehicle
            {
                Id = id,
                Start = CreateCoordinate(longitude: 0),
                Profile = RouteProfile.Trucking,
                RouteVehicle = new RouteVehicle { HeightInMeters = heightInMeters }
            };
        }

        private static FleetRoute CreateFleetRoute(string vehicleId, params double?[] longitudes)
        {
            return new FleetRoute
            {
                VehicleId = vehicleId,
                Duration = TimeSpan.FromMinutes(5),

                Stops = longitudes.Select(longitude => new FleetRouteStop
                {
                    Type = longitude is null ? FleetRouteStopType.Break : FleetRouteStopType.Delivery,
                    Location = longitude is null ? null : CreateCoordinate(longitude.Value)
                }).ToList()
            };
        }

        private static LineString CreatePath(params double[] longitudes) =>
            new LineString { Coordinates = longitudes.Select(CreateCoordinate).ToList() };

        private void SetupCapabilities(int maximumCoordinateCount, int maximumWaypointCount)
        {
            this.routeMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new RouteMatrixCapabilities { MaximumCoordinateCount = maximumCoordinateCount });

            this.routeServiceMock.Setup(service =>
                service.RetrieveRouteCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new RouteCapabilities { MaximumWaypointCount = maximumWaypointCount });
        }

        // Each travel time tells which places it is between.
        private void SetupRouteMatrices()
        {
            this.routeMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(It.IsAny<RouteMatrixRequest>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync((RouteMatrixRequest routeMatrixRequest, CancellationToken _) =>
                        CreateRouteMatrix(routeMatrixRequest.Origins, routeMatrixRequest.Destinations));
        }

        private static RouteMatrix CreateRouteMatrix(List<Coordinate> origins, List<Coordinate> destinations)
        {
            IEnumerable<RouteMatrixCell> cells =
                from origin in origins.Index()
                from destination in destinations.Index()
                select new RouteMatrixCell
                {
                    OriginIndex = origin.Index,
                    DestinationIndex = destination.Index,
                    Duration = TimeSpan.FromSeconds((origin.Item.Longitude * 10) + destination.Item.Longitude)
                };

            return new RouteMatrix { Cells = cells.ToList() };
        }

        private void SetupRoutes()
        {
            this.routeServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync((RouteRequest routeRequest, CancellationToken _) =>
                    [
                        new Route
                        {
                            Path = new LineString { Coordinates = [.. routeRequest.Waypoints] },
                            DistanceInMeters = 100
                        }
                    ]);
        }

        private void VerifyRouteRequest(RouteRequest expectedRouteRequest)
        {
            this.routeServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(
                    It.Is(SameAs(expectedRouteRequest)),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.fleetPlanServiceMock.VerifyNoOtherCalls();
            this.routeMatrixServiceMock.VerifyNoOtherCalls();
            this.routeServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}

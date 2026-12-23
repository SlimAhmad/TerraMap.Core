// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Tests.Unit.Services.Foundations.ValhallaRouteMatrices
{
    public partial class ValhallaRouteMatrixServiceTests
    {
        public static TheoryData<RouteProfile, string> Costings()
        {
            return new TheoryData<RouteProfile, string>
            {
                { RouteProfile.Driving, "auto" },
                { RouteProfile.Cycling, "bicycle" },
                { RouteProfile.Walking, "pedestrian" },
                { RouteProfile.Trucking, "truck" }
            };
        }

        [Theory]
        [MemberData(nameof(Costings))]
        public async Task ShouldRetrieveRouteMatrixAsync(RouteProfile routeProfile, string expectedCosting)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteMatrixRequest inputRouteMatrixRequest = CreateRouteMatrixRequest();
            inputRouteMatrixRequest.Profile = routeProfile;
            ValhallaMatrixRequest expectedValhallaMatrixRequest = CreateValhallaMatrixRequest(expectedCosting);

            var valhallaMatrixResponse = new ValhallaMatrixResponse
            {
                SourcesToTargets =
                [
                    [new ValhallaMatrixCell { Time = 60.5, Distance = 1.25 }],
                    [new ValhallaMatrixCell { Distance = 0 }]
                ]
            };

            var expectedCell = new RouteMatrixCell
            {
                OriginIndex = 0,
                DestinationIndex = 0,
                Duration = TimeSpan.FromSeconds(60.5),
                DistanceInMeters = 1250
            };

            var expectedUnreachableCell = new RouteMatrixCell { OriginIndex = 1, DestinationIndex = 0 };

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostMatrixRequestAsync(
                    It.Is(SameValhallaMatrixRequestAs(expectedValhallaMatrixRequest)),
                    cancellationToken))
                        .ReturnsAsync(valhallaMatrixResponse);

            // when
            RouteMatrix actualRouteMatrix =
                await this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    inputRouteMatrixRequest,
                    cancellationToken);

            // then
            actualRouteMatrix.Cells.Should().BeEquivalentTo(
                [expectedCell, expectedUnreachableCell],
                options => options.WithStrictOrdering());

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostMatrixRequestAsync(
                    It.Is(SameValhallaMatrixRequestAs(expectedValhallaMatrixRequest)),
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveRouteMatrixForTruckAsync()
        {
            // given
            RouteMatrixRequest inputRouteMatrixRequest = CreateRouteMatrixRequest();
            inputRouteMatrixRequest.Profile = RouteProfile.Trucking;

            inputRouteMatrixRequest.Vehicle = new RouteVehicle
            {
                HeightInMeters = 3.8,
                WidthInMeters = 2.5,
                LengthInMeters = 16.5,
                WeightInTonnes = 30,
                AxleLoadInTonnes = 10,
                IsCarryingHazardousGoods = true
            };

            ValhallaMatrixRequest expectedValhallaMatrixRequest = CreateValhallaMatrixRequest(costing: "truck");

            expectedValhallaMatrixRequest.CostingOptions = new ValhallaCostingOptions
            {
                Truck = new ValhallaVehicleOptions
                {
                    Height = 3.8,
                    Width = 2.5,
                    Length = 16.5,
                    Weight = 30,
                    AxleLoad = 10,
                    Hazmat = true
                }
            };

            var valhallaMatrixResponse = new ValhallaMatrixResponse
            {
                SourcesToTargets = [[new ValhallaMatrixCell()], [new ValhallaMatrixCell()]]
            };

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostMatrixRequestAsync(
                    It.Is(SameValhallaMatrixRequestAs(expectedValhallaMatrixRequest)),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(valhallaMatrixResponse);

            // when
            RouteMatrix actualRouteMatrix =
                await this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    inputRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualRouteMatrix.Cells.Should().HaveCount(2);
        }

        [Fact]
        public async Task ShouldRetrieveUnreachableCellsIfServerFindsNoPathAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();
            var valhallaMatrixResponse = new ValhallaMatrixResponse { ErrorCode = 442, Error = GetRandomString() };

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostMatrixRequestAsync(It.IsAny<ValhallaMatrixRequest>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(valhallaMatrixResponse);

            // when
            RouteMatrix actualRouteMatrix =
                await this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualRouteMatrix.Cells.Should().HaveCount(2);
            actualRouteMatrix.Cells.Should().OnlyContain(cell => cell.Duration == null);
        }

        private static ValhallaMatrixRequest CreateValhallaMatrixRequest(string costing)
        {
            return new ValhallaMatrixRequest
            {
                Sources =
                [
                    new ValhallaLocation { Lat = 6.5, Lon = 3.4 },
                    new ValhallaLocation { Lat = -6.25, Lon = -0.0000001 }
                ],

                Targets = [new ValhallaLocation { Lat = 6.6, Lon = 3.5 }],
                Costing = costing,
                Units = "kilometers"
            };
        }
    }
}

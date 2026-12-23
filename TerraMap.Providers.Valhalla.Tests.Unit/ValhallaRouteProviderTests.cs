// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.Routes.Exceptions;
using TerraMap.Providers.Valhalla.Models.Configurations;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions;
using TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Tests.Unit
{
    public class ValhallaRouteProviderTests
    {
        private readonly Mock<IValhallaRouteService> valhallaRouteServiceMock;
        private readonly ValhallaRouteProvider valhallaRouteProvider;

        public ValhallaRouteProviderTests()
        {
            this.valhallaRouteServiceMock = new Mock<IValhallaRouteService>();
            this.valhallaRouteProvider = new ValhallaRouteProvider(this.valhallaRouteServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new ValhallaRouteValidationException(GetRandomString(), innerException),
                    typeof(IRouteProviderValidationException)
                },
                {
                    new ValhallaRouteDependencyValidationException(GetRandomString(), innerException),
                    typeof(IRouteProviderValidationException)
                },
                {
                    new ValhallaRouteDependencyException(GetRandomString(), innerException),
                    typeof(IRouteProviderDependencyException)
                },
                {
                    new ValhallaRouteServiceException(GetRandomString(), innerException),
                    typeof(IRouteProviderServiceException)
                }
            };
        }

        [Fact]
        public async Task ShouldGetRoutesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = new Filler<RouteRequest>().Create();
            List<Route> returnedValue = new Filler<Route>().Create(count: 3).ToList();
            List<Route> expectedValue = returnedValue.DeepClone();

            this.valhallaRouteServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Route> actualValue =
                await this.valhallaRouteProvider.GetRoutesAsync(inputRouteRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.valhallaRouteServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken),
                    Times.Once);

            this.valhallaRouteServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            RouteRequest someRouteRequest = new Filler<RouteRequest>().Create();

            this.valhallaRouteServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Route>> getRoutesTask =
                this.valhallaRouteProvider.GetRoutesAsync(someRouteRequest, TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getRoutesTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public void ShouldDescribeWhatValhallaSupports()
        {
            // given
            var valhallaConfiguration = new ValhallaConfiguration();
            valhallaConfiguration.ServerUrl = "http://localhost:8002";

            var expectedRouteCapabilities = new RouteCapabilities
            {
                Profiles =
                [
                    RouteProfile.Driving,
                    RouteProfile.Cycling,
                    RouteProfile.Walking,
                    RouteProfile.Trucking
                ],

                MaximumWaypointCount = 20,

                VehicleLimits = new Dictionary<RouteProfile, List<RouteVehicleLimit>>
                {
                    [RouteProfile.Driving] = [RouteVehicleLimit.Height, RouteVehicleLimit.Width],

                    [RouteProfile.Trucking] =
                    [
                        RouteVehicleLimit.Height,
                        RouteVehicleLimit.Width,
                        RouteVehicleLimit.Length,
                        RouteVehicleLimit.Weight,
                        RouteVehicleLimit.AxleLoad,
                        RouteVehicleLimit.HazardousGoods
                    ]
                },

                IsAlternativesSupported = true,
                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var valhallaRouteProvider = new ValhallaRouteProvider(valhallaConfiguration);

            // then
            valhallaRouteProvider.Name.Should().Be("Valhalla");
            valhallaRouteProvider.Capabilities.Should().BeEquivalentTo(expectedRouteCapabilities);
        }

        [Fact]
        public void ShouldThrowArgumentExceptionOnCreateIfServerIsMissing()
        {
            // given
            var valhallaConfiguration = new ValhallaConfiguration();

            // when
            Action createAction = () => new ValhallaRouteProvider(valhallaConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

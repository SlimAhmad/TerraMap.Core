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
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.RouteMatrices.Exceptions;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Configurations;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRouteMatrices.Exceptions;
using TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRouteMatrices;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Tests.Unit
{
    public class ValhallaRouteMatrixProviderTests
    {
        private readonly Mock<IValhallaRouteMatrixService> valhallaRouteMatrixServiceMock;
        private readonly ValhallaRouteMatrixProvider valhallaRouteMatrixProvider;

        public ValhallaRouteMatrixProviderTests()
        {
            this.valhallaRouteMatrixServiceMock = new Mock<IValhallaRouteMatrixService>();
            this.valhallaRouteMatrixProvider = new ValhallaRouteMatrixProvider(this.valhallaRouteMatrixServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new ValhallaRouteMatrixValidationException(GetRandomString(), innerException),
                    typeof(IRouteMatrixProviderValidationException)
                },
                {
                    new ValhallaRouteMatrixDependencyValidationException(GetRandomString(), innerException),
                    typeof(IRouteMatrixProviderValidationException)
                },
                {
                    new ValhallaRouteMatrixDependencyException(GetRandomString(), innerException),
                    typeof(IRouteMatrixProviderDependencyException)
                },
                {
                    new ValhallaRouteMatrixServiceException(GetRandomString(), innerException),
                    typeof(IRouteMatrixProviderServiceException)
                }
            };
        }

        [Fact]
        public async Task ShouldGetRouteMatrixAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteMatrixRequest inputRouteMatrixRequest = new Filler<RouteMatrixRequest>().Create();
            RouteMatrix returnedValue = new Filler<RouteMatrix>().Create();
            RouteMatrix expectedValue = returnedValue.DeepClone();

            this.valhallaRouteMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            RouteMatrix actualValue =
                await this.valhallaRouteMatrixProvider.GetRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.valhallaRouteMatrixServiceMock.Verify(service =>
                service.RetrieveRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken),
                    Times.Once);

            this.valhallaRouteMatrixServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = new Filler<RouteMatrixRequest>().Create();

            this.valhallaRouteMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<RouteMatrix> getRouteMatrixTask =
                this.valhallaRouteMatrixProvider.GetRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getRouteMatrixTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public void ShouldDescribeWhatTheServerSupports()
        {
            // given
            var valhallaConfiguration = new ValhallaConfiguration();
            valhallaConfiguration.ServerUrl = "http://localhost:8002";

            var expectedRouteMatrixCapabilities = new RouteMatrixCapabilities
            {
                Profiles =
                [
                    RouteProfile.Driving,
                    RouteProfile.Cycling,
                    RouteProfile.Walking,
                    RouteProfile.Trucking
                ],

                MaximumCoordinateCount = 100,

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

                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var valhallaRouteMatrixProvider = new ValhallaRouteMatrixProvider(valhallaConfiguration);

            // then
            valhallaRouteMatrixProvider.Name.Should().Be("Valhalla");
            valhallaRouteMatrixProvider.Capabilities.Should().BeEquivalentTo(expectedRouteMatrixCapabilities);
        }

        [Fact]
        public void ShouldThrowArgumentExceptionOnCreateIfServerIsMissing()
        {
            // given
            var valhallaConfiguration = new ValhallaConfiguration();

            // when
            Action createAction = () => new ValhallaRouteMatrixProvider(valhallaConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

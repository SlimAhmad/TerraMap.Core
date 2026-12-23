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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.MatchedRoutes.Exceptions;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxMatchedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxMatchedRouteProviderTests
    {
        private readonly Mock<IMapboxMatchedRouteService> mapboxMatchedRouteServiceMock;
        private readonly MapboxMatchedRouteProvider mapboxMatchedRouteProvider;

        public MapboxMatchedRouteProviderTests()
        {
            this.mapboxMatchedRouteServiceMock = new Mock<IMapboxMatchedRouteService>();
            this.mapboxMatchedRouteProvider = new MapboxMatchedRouteProvider(this.mapboxMatchedRouteServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new MapboxMatchedRouteValidationException(GetRandomString(), innerException),
                    typeof(IMatchedRouteProviderValidationException)
                },
                {
                    new MapboxMatchedRouteDependencyValidationException(GetRandomString(), innerException),
                    typeof(IMatchedRouteProviderValidationException)
                },
                {
                    new MapboxMatchedRouteDependencyException(GetRandomString(), innerException),
                    typeof(IMatchedRouteProviderDependencyException)
                },
                {
                    new MapboxMatchedRouteServiceException(GetRandomString(), innerException),
                    typeof(IMatchedRouteProviderServiceException)
                }
            };
        }

        [Fact]
        public async Task ShouldGetMatchedRoutesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            MatchedRouteRequest inputMatchedRouteRequest = new Filler<MatchedRouteRequest>().WithDates().Create();
            List<MatchedRoute> returnedValue = new Filler<MatchedRoute>().Create(count: 3).ToList();
            List<MatchedRoute> expectedValue = returnedValue.DeepClone();

            this.mapboxMatchedRouteServiceMock.Setup(service =>
                service.RetrieveMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<MatchedRoute> actualValue =
                await this.mapboxMatchedRouteProvider.GetMatchedRoutesAsync(
                    inputMatchedRouteRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxMatchedRouteServiceMock.Verify(service =>
                service.RetrieveMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken),
                    Times.Once);

            this.mapboxMatchedRouteServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = new Filler<MatchedRouteRequest>().WithDates().Create();

            this.mapboxMatchedRouteServiceMock.Setup(service =>
                service.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<MatchedRoute>> getMatchedRoutesTask =
                this.mapboxMatchedRouteProvider.GetMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getMatchedRoutesTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ShouldDescribeWhatMapboxSupports(bool isTrafficIncluded)
        {
            // given
            var mapboxConfiguration = new MapboxConfiguration
            {
                AccessToken = "pk.test",
                IsTrafficIncluded = isTrafficIncluded
            };

            var expectedMatchedRouteCapabilities = new MatchedRouteCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                MaximumPointCount = 100,
                Attribution = "© Mapbox © OpenStreetMap"
            };

            // when
            using var mapboxMatchedRouteProvider = new MapboxMatchedRouteProvider(mapboxConfiguration);

            // then
            mapboxMatchedRouteProvider.Name.Should().Be("Mapbox");
            mapboxMatchedRouteProvider.Capabilities.Should().BeEquivalentTo(expectedMatchedRouteCapabilities);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        [InlineData("sk.secret")]
        public void ShouldThrowArgumentExceptionOnCreateIfAccessTokenIsInvalid(string invalidAccessToken)
        {
            // given
            var mapboxConfiguration = new MapboxConfiguration();
            mapboxConfiguration.AccessToken = invalidAccessToken;

            // when
            Action createAction = () => new MapboxMatchedRouteProvider(mapboxConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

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
using TerraMap.Providers.Osrm.Models.Configurations;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions;
using TerraMap.Providers.Osrm.Services.Foundations.OsrmRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Osrm.Tests.Unit
{
    public class OsrmRouteProviderTests
    {
        private readonly Mock<IOsrmRouteService> osrmRouteServiceMock;
        private readonly OsrmRouteProvider osrmRouteProvider;

        public OsrmRouteProviderTests()
        {
            this.osrmRouteServiceMock = new Mock<IOsrmRouteService>();
            this.osrmRouteProvider = new OsrmRouteProvider(this.osrmRouteServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new OsrmRouteValidationException(GetRandomString(), innerException),
                    typeof(IRouteProviderValidationException)
                },
                {
                    new OsrmRouteDependencyValidationException(GetRandomString(), innerException),
                    typeof(IRouteProviderValidationException)
                },
                {
                    new OsrmRouteDependencyException(GetRandomString(), innerException),
                    typeof(IRouteProviderDependencyException)
                },
                {
                    new OsrmRouteServiceException(GetRandomString(), innerException),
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

            this.osrmRouteServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Route> actualValue =
                await this.osrmRouteProvider.GetRoutesAsync(inputRouteRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.osrmRouteServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken),
                    Times.Once);

            this.osrmRouteServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            RouteRequest someRouteRequest = new Filler<RouteRequest>().Create();

            this.osrmRouteServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Route>> getRoutesTask =
                this.osrmRouteProvider.GetRoutesAsync(someRouteRequest, TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getRoutesTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public void ShouldDescribeWhatTheServersSupport()
        {
            // given
            var osrmConfiguration = new OsrmConfiguration();
            osrmConfiguration.ServerUrls[RouteProfile.Driving] = "http://localhost:5000";
            osrmConfiguration.ServerUrls[RouteProfile.Walking] = "http://localhost:5001";

            var expectedRouteCapabilities = new RouteCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Walking],
                MaximumWaypointCount = 500,
                IsAlternativesSupported = true,
                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var osrmRouteProvider = new OsrmRouteProvider(osrmConfiguration);

            // then
            osrmRouteProvider.Name.Should().Be("OSRM");
            osrmRouteProvider.Capabilities.Should().BeEquivalentTo(expectedRouteCapabilities);
        }

        [Fact]
        public void ShouldThrowArgumentExceptionOnCreateIfServersAreMissing()
        {
            // given
            var osrmConfiguration = new OsrmConfiguration();

            // when
            Action createAction = () => new OsrmRouteProvider(osrmConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

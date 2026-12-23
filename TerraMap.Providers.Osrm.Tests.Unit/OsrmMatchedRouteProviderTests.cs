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
using TerraMap.Providers.Osrm.Models.Configurations;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions;
using TerraMap.Providers.Osrm.Services.Foundations.OsrmMatchedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Osrm.Tests.Unit
{
    public class OsrmMatchedRouteProviderTests
    {
        private readonly Mock<IOsrmMatchedRouteService> osrmMatchedRouteServiceMock;
        private readonly OsrmMatchedRouteProvider osrmMatchedRouteProvider;

        public OsrmMatchedRouteProviderTests()
        {
            this.osrmMatchedRouteServiceMock = new Mock<IOsrmMatchedRouteService>();
            this.osrmMatchedRouteProvider = new OsrmMatchedRouteProvider(this.osrmMatchedRouteServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new OsrmMatchedRouteValidationException(GetRandomString(), innerException),
                    typeof(IMatchedRouteProviderValidationException)
                },
                {
                    new OsrmMatchedRouteDependencyValidationException(GetRandomString(), innerException),
                    typeof(IMatchedRouteProviderValidationException)
                },
                {
                    new OsrmMatchedRouteDependencyException(GetRandomString(), innerException),
                    typeof(IMatchedRouteProviderDependencyException)
                },
                {
                    new OsrmMatchedRouteServiceException(GetRandomString(), innerException),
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

            this.osrmMatchedRouteServiceMock.Setup(service =>
                service.RetrieveMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<MatchedRoute> actualValue =
                await this.osrmMatchedRouteProvider.GetMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.osrmMatchedRouteServiceMock.Verify(service =>
                service.RetrieveMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken),
                    Times.Once);

            this.osrmMatchedRouteServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = new Filler<MatchedRouteRequest>().WithDates().Create();

            this.osrmMatchedRouteServiceMock.Setup(service =>
                service.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<MatchedRoute>> getMatchedRoutesTask =
                this.osrmMatchedRouteProvider.GetMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getMatchedRoutesTask.AsTask);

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

            var expectedMatchedRouteCapabilities = new MatchedRouteCapabilities
            {
                Profiles = [RouteProfile.Driving],
                MaximumPointCount = 100,
                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var osrmMatchedRouteProvider = new OsrmMatchedRouteProvider(osrmConfiguration);

            // then
            osrmMatchedRouteProvider.Name.Should().Be("OSRM");
            osrmMatchedRouteProvider.Capabilities.Should().BeEquivalentTo(expectedMatchedRouteCapabilities);
        }

        [Fact]
        public void ShouldThrowArgumentExceptionOnCreateIfServersAreMissing()
        {
            // given
            var osrmConfiguration = new OsrmConfiguration();

            // when
            Action createAction = () => new OsrmMatchedRouteProvider(osrmConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

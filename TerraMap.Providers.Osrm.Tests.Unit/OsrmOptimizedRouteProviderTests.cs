// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.OptimizedRoutes.Exceptions;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Configurations;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions;
using TerraMap.Providers.Osrm.Services.Foundations.OsrmOptimizedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Osrm.Tests.Unit
{
    public class OsrmOptimizedRouteProviderTests
    {
        private readonly Mock<IOsrmOptimizedRouteService> osrmOptimizedRouteServiceMock;
        private readonly OsrmOptimizedRouteProvider osrmOptimizedRouteProvider;

        public OsrmOptimizedRouteProviderTests()
        {
            this.osrmOptimizedRouteServiceMock = new Mock<IOsrmOptimizedRouteService>();

            this.osrmOptimizedRouteProvider =
                new OsrmOptimizedRouteProvider(this.osrmOptimizedRouteServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new OsrmOptimizedRouteValidationException(GetRandomString(), innerException),
                    typeof(IOptimizedRouteProviderValidationException)
                },
                {
                    new OsrmOptimizedRouteDependencyValidationException(GetRandomString(), innerException),
                    typeof(IOptimizedRouteProviderValidationException)
                },
                {
                    new OsrmOptimizedRouteDependencyException(GetRandomString(), innerException),
                    typeof(IOptimizedRouteProviderDependencyException)
                },
                {
                    new OsrmOptimizedRouteServiceException(GetRandomString(), innerException),
                    typeof(IOptimizedRouteProviderServiceException)
                }
            };
        }

        [Fact]
        public async Task ShouldGetOptimizedRouteAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OptimizedRouteRequest inputOptimizedRouteRequest = new Filler<OptimizedRouteRequest>().Create();
            OptimizedRoute returnedValue = new Filler<OptimizedRoute>().Create();
            OptimizedRoute expectedValue = returnedValue.DeepClone();

            this.osrmOptimizedRouteServiceMock.Setup(service =>
                service.RetrieveOptimizedRouteAsync(inputOptimizedRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            OptimizedRoute actualValue =
                await this.osrmOptimizedRouteProvider.GetOptimizedRouteAsync(
                    inputOptimizedRouteRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.osrmOptimizedRouteServiceMock.Verify(service =>
                service.RetrieveOptimizedRouteAsync(inputOptimizedRouteRequest, cancellationToken),
                    Times.Once);

            this.osrmOptimizedRouteServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = new Filler<OptimizedRouteRequest>().Create();

            this.osrmOptimizedRouteServiceMock.Setup(service =>
                service.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<OptimizedRoute> getOptimizedRouteTask =
                this.osrmOptimizedRouteProvider.GetOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getOptimizedRouteTask.AsTask);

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

            var expectedOptimizedRouteCapabilities = new OptimizedRouteCapabilities
            {
                Profiles = [RouteProfile.Driving],
                MaximumStopCount = 100,
                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var osrmOptimizedRouteProvider = new OsrmOptimizedRouteProvider(osrmConfiguration);

            // then
            osrmOptimizedRouteProvider.Name.Should().Be("OSRM");
            osrmOptimizedRouteProvider.Capabilities.Should().BeEquivalentTo(expectedOptimizedRouteCapabilities);
        }

        [Fact]
        public void ShouldThrowArgumentExceptionOnCreateIfServersAreMissing()
        {
            // given
            var osrmConfiguration = new OsrmConfiguration();

            // when
            Action createAction = () => new OsrmOptimizedRouteProvider(osrmConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

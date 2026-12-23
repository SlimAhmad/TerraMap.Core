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
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.RouteMatrices.Exceptions;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Configurations;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRouteMatrices.Exceptions;
using TerraMap.Providers.Osrm.Services.Foundations.OsrmRouteMatrices;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Osrm.Tests.Unit
{
    public class OsrmRouteMatrixProviderTests
    {
        private readonly Mock<IOsrmRouteMatrixService> osrmRouteMatrixServiceMock;
        private readonly OsrmRouteMatrixProvider osrmRouteMatrixProvider;

        public OsrmRouteMatrixProviderTests()
        {
            this.osrmRouteMatrixServiceMock = new Mock<IOsrmRouteMatrixService>();
            this.osrmRouteMatrixProvider = new OsrmRouteMatrixProvider(this.osrmRouteMatrixServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new OsrmRouteMatrixValidationException(GetRandomString(), innerException),
                    typeof(IRouteMatrixProviderValidationException)
                },
                {
                    new OsrmRouteMatrixDependencyValidationException(GetRandomString(), innerException),
                    typeof(IRouteMatrixProviderValidationException)
                },
                {
                    new OsrmRouteMatrixDependencyException(GetRandomString(), innerException),
                    typeof(IRouteMatrixProviderDependencyException)
                },
                {
                    new OsrmRouteMatrixServiceException(GetRandomString(), innerException),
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

            this.osrmRouteMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            RouteMatrix actualValue =
                await this.osrmRouteMatrixProvider.GetRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.osrmRouteMatrixServiceMock.Verify(service =>
                service.RetrieveRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken),
                    Times.Once);

            this.osrmRouteMatrixServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = new Filler<RouteMatrixRequest>().Create();

            this.osrmRouteMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<RouteMatrix> getRouteMatrixTask =
                this.osrmRouteMatrixProvider.GetRouteMatrixAsync(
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
        public void ShouldDescribeWhatTheServersSupport()
        {
            // given
            var osrmConfiguration = new OsrmConfiguration();
            osrmConfiguration.ServerUrls[RouteProfile.Driving] = "http://localhost:5000";

            var expectedRouteMatrixCapabilities = new RouteMatrixCapabilities
            {
                Profiles = [RouteProfile.Driving],
                MaximumCoordinateCount = 100,
                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var osrmRouteMatrixProvider = new OsrmRouteMatrixProvider(osrmConfiguration);

            // then
            osrmRouteMatrixProvider.Name.Should().Be("OSRM");
            osrmRouteMatrixProvider.Capabilities.Should().BeEquivalentTo(expectedRouteMatrixCapabilities);
        }

        [Fact]
        public void ShouldThrowArgumentExceptionOnCreateIfServersAreMissing()
        {
            // given
            var osrmConfiguration = new OsrmConfiguration();

            // when
            Action createAction = () => new OsrmRouteMatrixProvider(osrmConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

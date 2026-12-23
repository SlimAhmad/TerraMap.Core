// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.NavigationSessions.Exceptions;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Services.Orchestrations.MapboxTrips.Exceptions;
using TerraMap.Providers.Mapbox.Services.Orchestrations.MapboxTrips;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxNavigationProviderTests
    {
        private readonly Mock<IMapboxTripOrchestrationService> mapboxTripOrchestrationServiceMock;
        private readonly MapboxNavigationProvider mapboxNavigationProvider;

        public MapboxNavigationProviderTests()
        {
            this.mapboxTripOrchestrationServiceMock = new Mock<IMapboxTripOrchestrationService>();

            this.mapboxNavigationProvider =
                new MapboxNavigationProvider(this.mapboxTripOrchestrationServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new MapboxTripOrchestrationDependencyValidationException(GetRandomString(), innerException),
                    typeof(INavigationProviderValidationException)
                },
                {
                    new MapboxTripOrchestrationDependencyException(GetRandomString(), innerException),
                    typeof(INavigationProviderDependencyException)
                },
                {
                    new MapboxTripOrchestrationServiceException(GetRandomString(), innerException),
                    typeof(INavigationProviderServiceException)
                }
            };
        }

        [Fact]
        public async Task ShouldStartNavigationSessionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            NavigationRequest inputNavigationRequest = new Filler<NavigationRequest>().Create();
            NavigationSession returnedValue = new Filler<NavigationSession>().WithDates().Create();
            NavigationSession expectedValue = returnedValue.DeepClone();

            this.mapboxTripOrchestrationServiceMock.Setup(service =>
                service.StartTripAsync(inputNavigationRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationSession actualValue =
                await this.mapboxNavigationProvider.StartNavigationSessionAsync(
                    inputNavigationRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxTripOrchestrationServiceMock.Verify(service =>
                service.StartTripAsync(inputNavigationRequest, cancellationToken),
                    Times.Once);

            this.mapboxTripOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnStartIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            NavigationRequest someNavigationRequest = new Filler<NavigationRequest>().Create();

            this.mapboxTripOrchestrationServiceMock.Setup(service =>
                service.StartTripAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.mapboxNavigationProvider.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(startNavigationSessionTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public async Task ShouldGetNavigationProgressAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputNavigationSessionId = Guid.NewGuid();
            NavigationProgress returnedValue = new Filler<NavigationProgress>().WithDates().Create();
            NavigationProgress expectedValue = returnedValue.DeepClone();

            this.mapboxTripOrchestrationServiceMock.Setup(service =>
                service.GuideTripByIdAsync(inputNavigationSessionId, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationProgress actualValue =
                await this.mapboxNavigationProvider.GetNavigationProgressAsync(
                    inputNavigationSessionId,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxTripOrchestrationServiceMock.Verify(service =>
                service.GuideTripByIdAsync(inputNavigationSessionId, cancellationToken),
                    Times.Once);

            this.mapboxTripOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetProgressIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();

            this.mapboxTripOrchestrationServiceMock.Setup(service =>
                service.GuideTripByIdAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationProgress> getNavigationProgressTask =
                this.mapboxNavigationProvider.GetNavigationProgressAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getNavigationProgressTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public async Task ShouldStopNavigationSessionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputNavigationSessionId = Guid.NewGuid();
            NavigationSession returnedValue = new Filler<NavigationSession>().WithDates().Create();
            NavigationSession expectedValue = returnedValue.DeepClone();

            this.mapboxTripOrchestrationServiceMock.Setup(service =>
                service.StopTripByIdAsync(inputNavigationSessionId, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationSession actualValue =
                await this.mapboxNavigationProvider.StopNavigationSessionAsync(
                    inputNavigationSessionId,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxTripOrchestrationServiceMock.Verify(service =>
                service.StopTripByIdAsync(inputNavigationSessionId, cancellationToken),
                    Times.Once);

            this.mapboxTripOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnStopIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();

            this.mapboxTripOrchestrationServiceMock.Setup(service =>
                service.StopTripByIdAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.mapboxNavigationProvider.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(stopNavigationSessionTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void ShouldDescribeWhatMapboxSupports(bool isVoiceProvided)
        {
            // given
            IVoiceProvider voiceProvider = isVoiceProvided ? new Mock<IVoiceProvider>().Object : null;

            var expectedNavigationCapabilities = new NavigationCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                IsVoiceSupported = isVoiceProvided,
                Attribution = "© Mapbox © OpenStreetMap"
            };

            // when
            var mapboxNavigationProvider = new MapboxNavigationProvider(
                mapboxConfiguration: new MapboxConfiguration(),
                voiceProvider,
                mapboxTripBroker: new Mock<IMapboxTripBroker>().Object);

            // then
            mapboxNavigationProvider.Name.Should().Be("Mapbox");
            mapboxNavigationProvider.Capabilities.Should().BeEquivalentTo(expectedNavigationCapabilities);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

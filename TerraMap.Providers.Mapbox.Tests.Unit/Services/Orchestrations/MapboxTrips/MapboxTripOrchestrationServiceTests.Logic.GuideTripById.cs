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
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Orchestrations.MapboxTrips
{
    public partial class MapboxTripOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldGuideTripByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputTripId = Guid.NewGuid();
            MapboxTripUpdate mapboxTripUpdate = CreateMapboxTripUpdate();
            NavigationProgress expectedNavigationProgress = mapboxTripUpdate.Progress.DeepClone();

            this.mapboxTripServiceMock.Setup(service =>
                service.RetrieveTripUpdateByIdAsync(inputTripId, cancellationToken))
                    .ReturnsAsync(mapboxTripUpdate);

            // when
            NavigationProgress actualNavigationProgress =
                await this.mapboxTripOrchestrationService.GuideTripByIdAsync(
                    inputTripId,
                    cancellationToken);

            // then
            actualNavigationProgress.Should().BeEquivalentTo(expectedNavigationProgress);

            this.mapboxTripServiceMock.Verify(service =>
                service.RetrieveTripUpdateByIdAsync(inputTripId, cancellationToken),
                    Times.Once);

            this.voiceInstructionServiceMock.Verify(service =>
                service.SpeakVoiceInstructionAsync(mapboxTripUpdate.VoiceInstruction, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldGuideTripByIdIfThereIsNothingToSayAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputTripId = Guid.NewGuid();
            MapboxTripUpdate mapboxTripUpdate = CreateMapboxTripUpdate();
            mapboxTripUpdate.VoiceInstruction = null;
            NavigationProgress expectedNavigationProgress = mapboxTripUpdate.Progress.DeepClone();

            this.mapboxTripServiceMock.Setup(service =>
                service.RetrieveTripUpdateByIdAsync(inputTripId, cancellationToken))
                    .ReturnsAsync(mapboxTripUpdate);

            // when
            NavigationProgress actualNavigationProgress =
                await this.mapboxTripOrchestrationService.GuideTripByIdAsync(
                    inputTripId,
                    cancellationToken);

            // then
            actualNavigationProgress.Should().BeEquivalentTo(expectedNavigationProgress);

            this.mapboxTripServiceMock.Verify(service =>
                service.RetrieveTripUpdateByIdAsync(inputTripId, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(VoiceExceptions))]
        public async Task ShouldGuideTripByIdIfVoiceFailsAsync(Xeption voiceException)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputTripId = Guid.NewGuid();
            MapboxTripUpdate mapboxTripUpdate = CreateMapboxTripUpdate();
            NavigationProgress expectedNavigationProgress = mapboxTripUpdate.Progress.DeepClone();

            this.mapboxTripServiceMock.Setup(service =>
                service.RetrieveTripUpdateByIdAsync(inputTripId, cancellationToken))
                    .ReturnsAsync(mapboxTripUpdate);

            this.voiceInstructionServiceMock.Setup(service =>
                service.SpeakVoiceInstructionAsync(mapboxTripUpdate.VoiceInstruction, cancellationToken))
                    .ThrowsAsync(voiceException);

            // when
            NavigationProgress actualNavigationProgress =
                await this.mapboxTripOrchestrationService.GuideTripByIdAsync(
                    inputTripId,
                    cancellationToken);

            // then
            actualNavigationProgress.Should().BeEquivalentTo(expectedNavigationProgress);

            this.mapboxTripServiceMock.Verify(service =>
                service.RetrieveTripUpdateByIdAsync(inputTripId, cancellationToken),
                    Times.Once);

            this.voiceInstructionServiceMock.Verify(service =>
                service.SpeakVoiceInstructionAsync(mapboxTripUpdate.VoiceInstruction, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        private static MapboxTripUpdate CreateMapboxTripUpdate() =>
            new Filler<MapboxTripUpdate>().WithDates().Create();
    }
}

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
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Orchestrations.TripGuidances
{
    public partial class TripGuidanceOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldGuideTripByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            DateTimeOffset lastRecordedAt = storedTrip.Location.RecordedAt;
            Location nextLocation = CreateRandomTrip().Location;
            Trip advancedTrip = CreateRandomTrip();
            advancedTrip.VoiceInstruction = new Filler<VoiceInstruction>().Create();

            this.tripProcessingServiceMock.Setup(service =>
                service.RetrieveTripByIdAsync(storedTrip.Id, cancellationToken))
                    .ReturnsAsync(storedTrip);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(
                    It.Is<LocationRequest>(request => request.RecordedAfter == lastRecordedAt),
                    cancellationToken))
                        .ReturnsAsync(nextLocation);

            this.tripProcessingServiceMock.Setup(service =>
                service.AdvanceTripAsync(storedTrip.Id, nextLocation, cancellationToken))
                    .ReturnsAsync(advancedTrip);

            // when
            Trip actualTrip =
                await this.tripGuidanceOrchestrationService.GuideTripByIdAsync(
                    storedTrip.Id,
                    cancellationToken);

            // then
            actualTrip.Should().BeSameAs(advancedTrip);

            this.tripProcessingServiceMock.Verify(service =>
                service.RetrieveTripByIdAsync(storedTrip.Id, cancellationToken),
                    Times.Once);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), cancellationToken),
                    Times.Once);

            this.tripProcessingServiceMock.Verify(service =>
                service.AdvanceTripAsync(storedTrip.Id, nextLocation, cancellationToken),
                    Times.Once);

            this.voiceInstructionProcessingServiceMock.Verify(service =>
                service.SpeakVoiceInstructionAsync(advancedTrip.VoiceInstruction, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(VoiceExceptions))]
        public async Task ShouldGuideTripByIdIfVoiceFailsAsync(Xeption voiceException)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip storedTrip = CreateRandomTrip();
            DateTimeOffset lastRecordedAt = storedTrip.Location.RecordedAt;
            Location nextLocation = CreateRandomTrip().Location;
            Trip advancedTrip = CreateRandomTrip();
            advancedTrip.VoiceInstruction = new Filler<VoiceInstruction>().Create();

            this.tripProcessingServiceMock.Setup(service =>
                service.RetrieveTripByIdAsync(storedTrip.Id, cancellationToken))
                    .ReturnsAsync(storedTrip);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(
                    It.Is<LocationRequest>(request => request.RecordedAfter == lastRecordedAt),
                    cancellationToken))
                        .ReturnsAsync(nextLocation);

            this.tripProcessingServiceMock.Setup(service =>
                service.AdvanceTripAsync(storedTrip.Id, nextLocation, cancellationToken))
                    .ReturnsAsync(advancedTrip);

            this.voiceInstructionProcessingServiceMock.Setup(service =>
                service.SpeakVoiceInstructionAsync(advancedTrip.VoiceInstruction, cancellationToken))
                    .ThrowsAsync(voiceException);

            // when
            Trip actualTrip =
                await this.tripGuidanceOrchestrationService.GuideTripByIdAsync(
                    storedTrip.Id,
                    cancellationToken);

            // then
            actualTrip.Should().BeSameAs(advancedTrip);

            this.tripProcessingServiceMock.Verify(service =>
                service.RetrieveTripByIdAsync(storedTrip.Id, cancellationToken),
                    Times.Once);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), cancellationToken),
                    Times.Once);

            this.tripProcessingServiceMock.Verify(service =>
                service.AdvanceTripAsync(storedTrip.Id, nextLocation, cancellationToken),
                    Times.Once);

            this.voiceInstructionProcessingServiceMock.Verify(service =>
                service.SpeakVoiceInstructionAsync(advancedTrip.VoiceInstruction, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Navigation.Models.Services.Processings.VoiceInstructions.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.VoiceInstructions
{
    public partial class VoiceInstructionProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnSpeakIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            VoiceInstruction someVoiceInstruction = CreateRandomVoiceInstruction();

            var expectedVoiceInstructionProcessingDependencyValidationException =
                new VoiceInstructionProcessingDependencyValidationException(
                    message: "Voice instruction processing dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.voiceInstructionServiceMock.Setup(service =>
                service.SpeakVoiceInstructionAsync(someVoiceInstruction, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionProcessingService.SpeakVoiceInstructionAsync(
                    someVoiceInstruction,
                    TestContext.Current.CancellationToken);

            VoiceInstructionProcessingDependencyValidationException actualVoiceInstructionProcessingDependencyValidationException =
                await Assert.ThrowsAsync<VoiceInstructionProcessingDependencyValidationException>(
                    speakVoiceInstructionTask.AsTask);

            // then
            actualVoiceInstructionProcessingDependencyValidationException.Should().BeEquivalentTo(
                expectedVoiceInstructionProcessingDependencyValidationException);

            this.voiceInstructionServiceMock.Verify(service =>
                service.SpeakVoiceInstructionAsync(someVoiceInstruction, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVoiceInstructionProcessingDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}

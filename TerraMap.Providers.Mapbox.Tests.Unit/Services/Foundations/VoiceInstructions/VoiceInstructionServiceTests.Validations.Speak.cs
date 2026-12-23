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
using TerraMap.Providers.Mapbox.Models.Services.Foundations.VoiceInstructions.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.VoiceInstructions
{
    public partial class VoiceInstructionServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnSpeakIfVoiceInstructionIsInvalidAndLogItAsync(
            string invalidText)
        {
            // given
            var invalidVoiceInstruction = new VoiceInstruction();
            invalidVoiceInstruction.Text = invalidText;

            var invalidVoiceInstructionException =
                new InvalidVoiceInstructionException(
                    message: "Voice instruction is invalid, fix the errors and try again.");

            invalidVoiceInstructionException.AddData(
                key: "Text",
                values: "Text is required");

            var expectedVoiceInstructionValidationException =
                new VoiceInstructionValidationException(
                    message: "Voice instruction validation error occurred, fix the errors and try again.",
                    innerException: invalidVoiceInstructionException);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionService.SpeakVoiceInstructionAsync(
                    invalidVoiceInstruction,
                    TestContext.Current.CancellationToken);

            VoiceInstructionValidationException actualVoiceInstructionValidationException =
                await Assert.ThrowsAsync<VoiceInstructionValidationException>(
                    speakVoiceInstructionTask.AsTask);

            // then
            actualVoiceInstructionValidationException.Should().BeEquivalentTo(
                expectedVoiceInstructionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVoiceInstructionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSpeakIfVoiceInstructionIsNullAndLogItAsync()
        {
            // given
            VoiceInstruction nullVoiceInstruction = null;

            var nullVoiceInstructionException =
                new NullVoiceInstructionException(
                    message: "Voice instruction is null.");

            var expectedVoiceInstructionValidationException =
                new VoiceInstructionValidationException(
                    message: "Voice instruction validation error occurred, fix the errors and try again.",
                    innerException: nullVoiceInstructionException);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionService.SpeakVoiceInstructionAsync(
                    nullVoiceInstruction,
                    TestContext.Current.CancellationToken);

            VoiceInstructionValidationException actualVoiceInstructionValidationException =
                await Assert.ThrowsAsync<VoiceInstructionValidationException>(
                    speakVoiceInstructionTask.AsTask);

            // then
            actualVoiceInstructionValidationException.Should().BeEquivalentTo(
                expectedVoiceInstructionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVoiceInstructionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}

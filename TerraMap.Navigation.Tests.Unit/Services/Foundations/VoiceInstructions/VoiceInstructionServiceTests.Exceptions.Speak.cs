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
using TerraMap.Navigation.Models.Services.Foundations.VoiceInstructions.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.VoiceInstructions
{
    public partial class VoiceInstructionServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnSpeakIfProviderRejectsAndLogItAsync()
        {
            // given
            VoiceInstruction someVoiceInstruction = CreateRandomVoiceInstruction();
            var providerException = new FakeVoiceProviderValidationException(GetRandomString());

            var rejectedVoiceInstructionException =
                new RejectedVoiceInstructionException(
                    message: "Voice instruction was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedVoiceInstructionDependencyValidationException =
                new VoiceInstructionDependencyValidationException(
                    message: "Voice instruction dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedVoiceInstructionException);

            this.voiceBrokerMock.Setup(broker =>
                broker.SpeakVoiceInstructionAsync(
                    It.IsAny<VoiceInstruction>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionService.SpeakVoiceInstructionAsync(
                    someVoiceInstruction,
                    TestContext.Current.CancellationToken);

            VoiceInstructionDependencyValidationException actualVoiceInstructionDependencyValidationException =
                await Assert.ThrowsAsync<VoiceInstructionDependencyValidationException>(
                    speakVoiceInstructionTask.AsTask);

            // then
            actualVoiceInstructionDependencyValidationException.Should().BeEquivalentTo(
                expectedVoiceInstructionDependencyValidationException);

            this.voiceBrokerMock.Verify(broker =>
                broker.SpeakVoiceInstructionAsync(
                    It.IsAny<VoiceInstruction>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVoiceInstructionDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderExceptions))]
        public async Task ShouldThrowDependencyExceptionOnSpeakIfProviderFailsAndLogItAsync(Exception providerException)
        {
            // given
            VoiceInstruction someVoiceInstruction = CreateRandomVoiceInstruction();

            var failedVoiceInstructionDependencyException =
                new FailedVoiceInstructionDependencyException(
                    message: "Failed voice instruction dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedVoiceInstructionDependencyException =
                new VoiceInstructionDependencyException(
                    message: "Voice instruction dependency error occurred, contact support.",
                    innerException: failedVoiceInstructionDependencyException);

            this.voiceBrokerMock.Setup(broker =>
                broker.SpeakVoiceInstructionAsync(
                    It.IsAny<VoiceInstruction>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionService.SpeakVoiceInstructionAsync(
                    someVoiceInstruction,
                    TestContext.Current.CancellationToken);

            VoiceInstructionDependencyException actualVoiceInstructionDependencyException =
                await Assert.ThrowsAsync<VoiceInstructionDependencyException>(
                    speakVoiceInstructionTask.AsTask);

            // then
            actualVoiceInstructionDependencyException.Should().BeEquivalentTo(
                expectedVoiceInstructionDependencyException);

            this.voiceBrokerMock.Verify(broker =>
                broker.SpeakVoiceInstructionAsync(
                    It.IsAny<VoiceInstruction>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVoiceInstructionDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnSpeakIfTimeoutOccursAndLogItAsync()
        {
            // given
            VoiceInstruction someVoiceInstruction = CreateRandomVoiceInstruction();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutVoiceInstructionException =
                new TimeoutVoiceInstructionException(
                    message: "Failed voice instruction timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedVoiceInstructionDependencyException =
                new VoiceInstructionDependencyException(
                    message: "Voice instruction dependency error occurred, contact support.",
                    innerException: timeoutVoiceInstructionException);

            this.voiceBrokerMock.Setup(broker =>
                broker.SpeakVoiceInstructionAsync(
                    It.IsAny<VoiceInstruction>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionService.SpeakVoiceInstructionAsync(
                    someVoiceInstruction,
                    TestContext.Current.CancellationToken);

            VoiceInstructionDependencyException actualVoiceInstructionDependencyException =
                await Assert.ThrowsAsync<VoiceInstructionDependencyException>(
                    speakVoiceInstructionTask.AsTask);

            // then
            actualVoiceInstructionDependencyException.Should().BeEquivalentTo(
                expectedVoiceInstructionDependencyException);

            this.voiceBrokerMock.Verify(broker =>
                broker.SpeakVoiceInstructionAsync(
                    It.IsAny<VoiceInstruction>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVoiceInstructionDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnSpeakAsync()
        {
            // given
            VoiceInstruction someVoiceInstruction = CreateRandomVoiceInstruction();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionService.SpeakVoiceInstructionAsync(
                    someVoiceInstruction,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                speakVoiceInstructionTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}

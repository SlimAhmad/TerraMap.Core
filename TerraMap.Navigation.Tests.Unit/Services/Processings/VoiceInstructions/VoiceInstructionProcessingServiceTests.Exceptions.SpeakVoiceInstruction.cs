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
                    message: "Voice instruction processing dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.voiceInstructionServiceMock.Setup(service =>
                service.SpeakVoiceInstructionAsync(someVoiceInstruction, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionProcessingService.SpeakVoiceInstructionAsync(
                    someVoiceInstruction,
                    TestContext.Current.CancellationToken);

            VoiceInstructionProcessingDependencyValidationException
                actualVoiceInstructionProcessingDependencyValidationException =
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

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnSpeakIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            VoiceInstruction someVoiceInstruction = CreateRandomVoiceInstruction();

            var expectedVoiceInstructionProcessingDependencyException =
                new VoiceInstructionProcessingDependencyException(
                    message: "Voice instruction processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.voiceInstructionServiceMock.Setup(service =>
                service.SpeakVoiceInstructionAsync(someVoiceInstruction, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionProcessingService.SpeakVoiceInstructionAsync(
                    someVoiceInstruction,
                    TestContext.Current.CancellationToken);

            VoiceInstructionProcessingDependencyException actualVoiceInstructionProcessingDependencyException =
                await Assert.ThrowsAsync<VoiceInstructionProcessingDependencyException>(
                    speakVoiceInstructionTask.AsTask);

            // then
            actualVoiceInstructionProcessingDependencyException.Should().BeEquivalentTo(
                expectedVoiceInstructionProcessingDependencyException);

            this.voiceInstructionServiceMock.Verify(service =>
                service.SpeakVoiceInstructionAsync(someVoiceInstruction, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVoiceInstructionProcessingDependencyException))),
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

            var timeoutVoiceInstructionProcessingException =
                new TimeoutVoiceInstructionProcessingException(
                    message: "Failed voice instruction processing timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedVoiceInstructionProcessingDependencyException =
                new VoiceInstructionProcessingDependencyException(
                    message: "Voice instruction processing dependency error occurred, contact support.",
                    innerException: timeoutVoiceInstructionProcessingException);

            this.voiceInstructionServiceMock.Setup(service =>
                service.SpeakVoiceInstructionAsync(someVoiceInstruction, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionProcessingService.SpeakVoiceInstructionAsync(
                    someVoiceInstruction,
                    TestContext.Current.CancellationToken);

            VoiceInstructionProcessingDependencyException actualVoiceInstructionProcessingDependencyException =
                await Assert.ThrowsAsync<VoiceInstructionProcessingDependencyException>(
                    speakVoiceInstructionTask.AsTask);

            // then
            actualVoiceInstructionProcessingDependencyException.Should().BeEquivalentTo(
                expectedVoiceInstructionProcessingDependencyException);

            this.voiceInstructionServiceMock.Verify(service =>
                service.SpeakVoiceInstructionAsync(someVoiceInstruction, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVoiceInstructionProcessingDependencyException))),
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
                this.voiceInstructionProcessingService.SpeakVoiceInstructionAsync(
                    someVoiceInstruction,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                speakVoiceInstructionTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnSpeakIfServiceErrorOccursAndLogItAsync()
        {
            // given
            VoiceInstruction someVoiceInstruction = CreateRandomVoiceInstruction();
            var serviceException = new Exception(GetRandomString());

            var failedVoiceInstructionProcessingServiceException =
                new FailedVoiceInstructionProcessingServiceException(
                    message: "Failed voice instruction processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedVoiceInstructionProcessingServiceException =
                new VoiceInstructionProcessingServiceException(
                    message: "Voice instruction processing service error occurred, contact support.",
                    innerException: failedVoiceInstructionProcessingServiceException);

            this.voiceInstructionServiceMock.Setup(service =>
                service.SpeakVoiceInstructionAsync(someVoiceInstruction, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<VoiceInstruction> speakVoiceInstructionTask =
                this.voiceInstructionProcessingService.SpeakVoiceInstructionAsync(
                    someVoiceInstruction,
                    TestContext.Current.CancellationToken);

            VoiceInstructionProcessingServiceException actualVoiceInstructionProcessingServiceException =
                await Assert.ThrowsAsync<VoiceInstructionProcessingServiceException>(
                    speakVoiceInstructionTask.AsTask);

            // then
            actualVoiceInstructionProcessingServiceException.Should().BeEquivalentTo(
                expectedVoiceInstructionProcessingServiceException);

            this.voiceInstructionServiceMock.Verify(service =>
                service.SpeakVoiceInstructionAsync(someVoiceInstruction, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVoiceInstructionProcessingServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}

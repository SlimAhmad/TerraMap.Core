// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.VoiceInstructions
{
    public partial class VoiceInstructionProcessingServiceTests
    {
        [Fact]
        public async Task ShouldSpeakVoiceInstructionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            VoiceInstruction inputVoiceInstruction = CreateRandomVoiceInstruction();

            this.voiceInstructionServiceMock.Setup(service =>
                service.SpeakVoiceInstructionAsync(inputVoiceInstruction, cancellationToken))
                    .ReturnsAsync(inputVoiceInstruction);

            // when
            VoiceInstruction actualVoiceInstruction =
                await this.voiceInstructionProcessingService.SpeakVoiceInstructionAsync(
                    inputVoiceInstruction,
                    cancellationToken);

            // then
            actualVoiceInstruction.Should().BeSameAs(inputVoiceInstruction);

            this.voiceInstructionServiceMock.Verify(service =>
                service.SpeakVoiceInstructionAsync(inputVoiceInstruction, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotSpeakIfThereIsNoVoiceInstructionAsync()
        {
            // given
            VoiceInstruction noVoiceInstruction = null;

            // when
            VoiceInstruction actualVoiceInstruction =
                await this.voiceInstructionProcessingService.SpeakVoiceInstructionAsync(
                    noVoiceInstruction,
                    TestContext.Current.CancellationToken);

            // then
            actualVoiceInstruction.Should().BeNull();
            VerifyNoOtherCalls();
        }
    }
}

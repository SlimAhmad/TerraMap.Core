// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.VoiceInstructions
{
    public partial class VoiceInstructionServiceTests
    {
        [Fact]
        public async Task ShouldSpeakVoiceInstructionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            VoiceInstruction inputVoiceInstruction = CreateRandomVoiceInstruction();
            VoiceInstruction expectedVoiceInstruction = inputVoiceInstruction.DeepClone();

            this.voiceBrokerMock.Setup(broker =>
                broker.SpeakVoiceInstructionAsync(inputVoiceInstruction, cancellationToken))
                    .ReturnsAsync(inputVoiceInstruction);

            // when
            VoiceInstruction actualVoiceInstruction =
                await this.voiceInstructionService.SpeakVoiceInstructionAsync(
                    inputVoiceInstruction,
                    cancellationToken);

            // then
            actualVoiceInstruction.Should().BeEquivalentTo(expectedVoiceInstruction);

            this.voiceBrokerMock.Verify(broker =>
                broker.SpeakVoiceInstructionAsync(inputVoiceInstruction, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}

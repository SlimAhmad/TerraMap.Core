// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Services.Foundations.VoiceInstructions;

namespace TerraMap.Navigation.Services.Processings.VoiceInstructions
{
    internal partial class VoiceInstructionProcessingService : IVoiceInstructionProcessingService
    {
        private readonly IVoiceInstructionService voiceInstructionService;
        private readonly ILoggingBroker loggingBroker;

        public VoiceInstructionProcessingService(IVoiceInstructionService voiceInstructionService, ILoggingBroker loggingBroker)
        {
            this.voiceInstructionService = voiceInstructionService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<VoiceInstruction> SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}

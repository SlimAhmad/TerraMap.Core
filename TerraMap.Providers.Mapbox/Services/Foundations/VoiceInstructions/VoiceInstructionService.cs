// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Voices;

namespace TerraMap.Providers.Mapbox.Services.Foundations.VoiceInstructions
{
    internal partial class VoiceInstructionService : IVoiceInstructionService
    {
        private readonly IVoiceBroker voiceBroker;
        private readonly ILoggingBroker loggingBroker;

        public VoiceInstructionService(IVoiceBroker voiceBroker, ILoggingBroker loggingBroker)
        {
            this.voiceBroker = voiceBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<VoiceInstruction> SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateVoiceInstructionOnSpeak(voiceInstruction);


            return await this.voiceBroker.SpeakVoiceInstructionAsync(voiceInstruction, cancellationToken);
        }, cancellationToken);
    }
}

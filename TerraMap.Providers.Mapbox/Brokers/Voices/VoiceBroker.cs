// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Providers.Mapbox.Brokers.Voices
{
    internal class VoiceBroker : IVoiceBroker
    {
        private readonly IVoiceProvider voiceProvider;

        public VoiceBroker(IVoiceProvider voiceProvider) =>
            this.voiceProvider = voiceProvider;

        public async ValueTask<VoiceInstruction> SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken = default)
        {
            return await this.voiceProvider.SpeakVoiceInstructionAsync(voiceInstruction, cancellationToken);
        }
    }
}

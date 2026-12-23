// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Navigation.Brokers.Voices
{
    /// <summary>
    /// Stands in for the voice provider when the app didn't configure one.
    /// </summary>
    internal class SilentVoiceBroker : IVoiceBroker
    {
        public async ValueTask<VoiceInstruction> SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken = default) =>
                voiceInstruction;
    }
}

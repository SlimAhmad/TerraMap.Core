// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.VoiceInstructions
{
    internal interface IVoiceInstructionService
    {
        ValueTask<VoiceInstruction> SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken = default);
    }
}

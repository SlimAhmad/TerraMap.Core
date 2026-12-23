// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Navigation.Tests.Acceptance.Clients.Navigations
{
    internal class FakeVoiceProvider : IVoiceProvider
    {
        public string Name => "Fake";
        public List<string> SpokenTexts { get; } = [];

        public async ValueTask<VoiceInstruction> SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken = default)
        {
            SpokenTexts.Add(voiceInstruction.Text);

            return voiceInstruction;
        }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Media;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Samples.Maui.Brokers.Voices
{
    /// <summary>
    /// Speaks the instructions with the voice of the phone.
    /// </summary>
    public class PhoneVoiceBroker : IVoiceProvider
    {
        public string Name => "Phone";

        /// <summary>
        /// Starts to speak, and doesn't wait for the end, because the trip goes on in the meantime.
        /// </summary>
        public ValueTask<VoiceInstruction> SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken = default)
        {
            _ = SpeakAsync(voiceInstruction.Text);

            return ValueTask.FromResult(voiceInstruction);
        }

        private static async Task SpeakAsync(string text)
        {
            try
            {
                await TextToSpeech.Default.SpeakAsync(text);
            }
            catch (Exception exception)
            {
                Trace.TraceWarning($"The phone can't speak: {exception.Message}");
            }
        }
    }
}

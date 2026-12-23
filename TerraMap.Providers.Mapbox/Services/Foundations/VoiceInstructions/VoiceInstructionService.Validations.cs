// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.VoiceInstructions.Exceptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.VoiceInstructions
{
    internal partial class VoiceInstructionService
    {
        private static void ValidateVoiceInstructionOnSpeak(VoiceInstruction voiceInstruction)
        {
            if (voiceInstruction is null)
            {
                throw new NullVoiceInstructionException(message: "Voice instruction is null.");
            }

            Validate(
                (Rule: IsInvalid(voiceInstruction.Text), Parameter: nameof(VoiceInstruction.Text)));
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidVoiceInstructionException =
                new InvalidVoiceInstructionException(
                    message: "Voice instruction is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidVoiceInstructionException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidVoiceInstructionException.ThrowIfContainsErrors();
        }
    }
}

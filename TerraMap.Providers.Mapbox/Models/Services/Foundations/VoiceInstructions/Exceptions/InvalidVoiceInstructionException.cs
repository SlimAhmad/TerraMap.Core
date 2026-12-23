// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.VoiceInstructions.Exceptions
{
    public class InvalidVoiceInstructionException : Xeption
    {
        public InvalidVoiceInstructionException(string message)
            : base(message)
        { }
    }
}

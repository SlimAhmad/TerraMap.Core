// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.VoiceInstructions.Exceptions
{
    public class NullVoiceInstructionException : Xeption
    {
        public NullVoiceInstructionException(string message)
            : base(message)
        { }
    }
}

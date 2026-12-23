// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.VoiceInstructions.Exceptions
{
    internal class VoiceInstructionDependencyException : Xeption
    {
        public VoiceInstructionDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

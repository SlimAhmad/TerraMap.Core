// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Processings.VoiceInstructions.Exceptions
{
    internal class VoiceInstructionProcessingDependencyValidationException : Xeption
    {
        public VoiceInstructionProcessingDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

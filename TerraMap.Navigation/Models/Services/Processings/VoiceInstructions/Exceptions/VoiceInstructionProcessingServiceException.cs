// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Processings.VoiceInstructions.Exceptions
{
    internal class VoiceInstructionProcessingServiceException : Xeption
    {
        public VoiceInstructionProcessingServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

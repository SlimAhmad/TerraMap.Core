// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Navigation.Models.Services.Processings.VoiceInstructions.Exceptions
{
    public class FailedVoiceInstructionProcessingServiceException : Xeption
    {
        public FailedVoiceInstructionProcessingServiceException(
            string message,
            Exception innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Capabilities.Exceptions
{
    internal class CapabilityServiceException : Xeption
    {
        public CapabilityServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

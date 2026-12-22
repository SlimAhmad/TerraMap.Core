// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Capabilities.Exceptions
{
    internal class CapabilityDependencyException : Xeption
    {
        public CapabilityDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

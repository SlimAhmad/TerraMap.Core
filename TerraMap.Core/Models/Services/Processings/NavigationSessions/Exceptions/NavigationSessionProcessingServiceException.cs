// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Processings.NavigationSessions.Exceptions
{
    internal class NavigationSessionProcessingServiceException : Xeption
    {
        public NavigationSessionProcessingServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

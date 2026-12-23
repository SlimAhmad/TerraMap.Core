// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Processings.NavigationSessions.Exceptions
{
    internal class NavigationSessionProcessingDependencyException : Xeption
    {
        public NavigationSessionProcessingDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

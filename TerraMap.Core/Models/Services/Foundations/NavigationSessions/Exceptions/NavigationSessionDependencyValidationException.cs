// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions
{
    internal class NavigationSessionDependencyValidationException : Xeption
    {
        public NavigationSessionDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

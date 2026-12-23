// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions
{
    internal class NavigationSessionDependencyException : Xeption
    {
        public NavigationSessionDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

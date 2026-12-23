// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions
{
    internal class NavigationCoordinationDependencyException : Xeption
    {
        public NavigationCoordinationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

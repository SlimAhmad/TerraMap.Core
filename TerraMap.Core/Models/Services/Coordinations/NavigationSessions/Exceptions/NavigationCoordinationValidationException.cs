// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions
{
    internal class NavigationCoordinationValidationException : Xeption
    {
        public NavigationCoordinationValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

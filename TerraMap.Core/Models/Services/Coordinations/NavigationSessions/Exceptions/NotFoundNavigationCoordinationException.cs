// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions
{
    public class NotFoundNavigationCoordinationException : Xeption
    {
        public NotFoundNavigationCoordinationException(string message)
            : base(message)
        { }
    }
}

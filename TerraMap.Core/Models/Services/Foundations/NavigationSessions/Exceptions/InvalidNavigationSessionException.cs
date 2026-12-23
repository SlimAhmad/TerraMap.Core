// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions
{
    public class InvalidNavigationSessionException : Xeption
    {
        public InvalidNavigationSessionException(string message)
            : base(message)
        { }
    }
}

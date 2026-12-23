// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions
{
    public class NullNavigationSessionException : Xeption
    {
        public NullNavigationSessionException(string message)
            : base(message)
        { }
    }
}

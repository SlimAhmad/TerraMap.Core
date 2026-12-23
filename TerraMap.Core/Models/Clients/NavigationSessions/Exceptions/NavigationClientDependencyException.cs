// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using Xeptions;

namespace TerraMap.Core.Models.Clients.NavigationSessions.Exceptions
{
    public class NavigationClientDependencyException : Xeption
    {
        public NavigationClientDependencyException(string message, Xeption innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions
{
    public class TimeoutNavigationCoordinationException : Xeption
    {
        public TimeoutNavigationCoordinationException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}

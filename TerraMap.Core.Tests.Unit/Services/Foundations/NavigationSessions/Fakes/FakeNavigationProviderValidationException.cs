// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.NavigationSessions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.NavigationSessions
{
    internal class FakeNavigationProviderValidationException : Exception, INavigationProviderValidationException
    {
        public FakeNavigationProviderValidationException(string message)
            : base(message)
        { }
    }
}

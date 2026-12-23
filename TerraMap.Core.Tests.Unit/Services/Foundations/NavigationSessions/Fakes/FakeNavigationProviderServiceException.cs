// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.NavigationSessions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.NavigationSessions
{
    internal class FakeNavigationProviderServiceException : Exception, INavigationProviderServiceException
    {
        public FakeNavigationProviderServiceException(string message)
            : base(message)
        { }
    }
}

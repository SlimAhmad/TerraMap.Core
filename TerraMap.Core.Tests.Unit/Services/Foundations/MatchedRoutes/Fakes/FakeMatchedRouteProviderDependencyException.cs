// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.MatchedRoutes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.MatchedRoutes
{
    internal class FakeMatchedRouteProviderDependencyException : Exception, IMatchedRouteProviderDependencyException
    {
        public FakeMatchedRouteProviderDependencyException(string message)
            : base(message)
        { }
    }
}

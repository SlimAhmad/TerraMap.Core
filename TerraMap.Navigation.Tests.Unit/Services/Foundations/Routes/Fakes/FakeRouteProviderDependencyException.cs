// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Routes.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Routes
{
    internal class FakeRouteProviderDependencyException : Exception, IRouteProviderDependencyException
    {
        public FakeRouteProviderDependencyException(string message)
            : base(message)
        { }
    }
}

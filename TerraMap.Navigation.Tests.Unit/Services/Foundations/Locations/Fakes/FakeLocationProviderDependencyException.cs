// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Locations.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Locations
{
    internal class FakeLocationProviderDependencyException : Exception, ILocationProviderDependencyException
    {
        public FakeLocationProviderDependencyException(string message)
            : base(message)
        { }
    }
}

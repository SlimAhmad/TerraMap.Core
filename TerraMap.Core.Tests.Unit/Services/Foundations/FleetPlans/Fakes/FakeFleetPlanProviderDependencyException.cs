// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.FleetPlans.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.FleetPlans
{
    internal class FakeFleetPlanProviderDependencyException : Exception, IFleetPlanProviderDependencyException
    {
        public FakeFleetPlanProviderDependencyException(string message)
            : base(message)
        { }
    }
}

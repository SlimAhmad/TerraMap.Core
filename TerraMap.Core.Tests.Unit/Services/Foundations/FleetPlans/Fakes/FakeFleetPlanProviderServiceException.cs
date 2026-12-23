// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.FleetPlans.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.FleetPlans
{
    internal class FakeFleetPlanProviderServiceException : Exception, IFleetPlanProviderServiceException
    {
        public FakeFleetPlanProviderServiceException(string message)
            : base(message)
        { }
    }
}

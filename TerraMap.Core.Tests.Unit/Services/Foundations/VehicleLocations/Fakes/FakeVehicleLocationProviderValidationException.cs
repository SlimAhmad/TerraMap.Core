// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.VehicleLocations.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.VehicleLocations
{
    internal class FakeVehicleLocationProviderValidationException
        : Exception, IVehicleLocationProviderValidationException
    {
        public FakeVehicleLocationProviderValidationException(string message)
            : base(message)
        { }
    }
}

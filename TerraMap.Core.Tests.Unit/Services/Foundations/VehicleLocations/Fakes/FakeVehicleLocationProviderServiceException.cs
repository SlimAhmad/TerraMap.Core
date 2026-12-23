// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.VehicleLocations.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.VehicleLocations
{
    internal class FakeVehicleLocationProviderServiceException
        : Exception, IVehicleLocationProviderServiceException
    {
        public FakeVehicleLocationProviderServiceException(string message)
            : base(message)
        { }
    }
}

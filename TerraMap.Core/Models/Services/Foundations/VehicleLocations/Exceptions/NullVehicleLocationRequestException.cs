// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions
{
    public class NullVehicleLocationRequestException : Xeption
    {
        public NullVehicleLocationRequestException(string message)
            : base(message)
        { }
    }
}

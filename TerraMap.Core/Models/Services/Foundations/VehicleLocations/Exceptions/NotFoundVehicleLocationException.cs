// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions
{
    public class NotFoundVehicleLocationException : Xeption
    {
        public NotFoundVehicleLocationException(string message)
            : base(message)
        { }
    }
}

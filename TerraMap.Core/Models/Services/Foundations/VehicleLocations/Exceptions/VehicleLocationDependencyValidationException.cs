// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions
{
    internal class VehicleLocationDependencyValidationException : Xeption
    {
        public VehicleLocationDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

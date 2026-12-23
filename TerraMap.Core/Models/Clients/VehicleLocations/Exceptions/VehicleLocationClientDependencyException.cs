// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using Xeptions;

namespace TerraMap.Core.Models.Clients.VehicleLocations.Exceptions
{
    public class VehicleLocationClientDependencyException : Xeption
    {
        public VehicleLocationClientDependencyException(string message, Xeption innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}

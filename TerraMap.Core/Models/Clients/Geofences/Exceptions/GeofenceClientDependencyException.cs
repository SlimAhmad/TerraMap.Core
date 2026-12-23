// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using Xeptions;

namespace TerraMap.Core.Models.Clients.Geofences.Exceptions
{
    public class GeofenceClientDependencyException : Xeption
    {
        public GeofenceClientDependencyException(string message, Xeption innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}

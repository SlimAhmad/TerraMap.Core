// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Processings.Geofences.Exceptions
{
    internal class GeofenceProcessingDependencyException : Xeption
    {
        public GeofenceProcessingDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

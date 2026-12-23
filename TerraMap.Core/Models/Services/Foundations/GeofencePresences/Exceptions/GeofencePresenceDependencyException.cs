// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.GeofencePresences.Exceptions
{
    internal class GeofencePresenceDependencyException : Xeption
    {
        public GeofencePresenceDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

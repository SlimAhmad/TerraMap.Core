// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Coordinations.Markers.Exceptions
{
    internal class MarkerCoordinationDependencyException : Xeption
    {
        public MarkerCoordinationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Coordinations.Markers.Exceptions
{
    internal class MarkerCoordinationServiceException : Xeption
    {
        public MarkerCoordinationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

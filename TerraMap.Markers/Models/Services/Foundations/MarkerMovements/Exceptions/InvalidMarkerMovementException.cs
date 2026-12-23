// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions
{
    internal class InvalidMarkerMovementException : Xeption
    {
        public InvalidMarkerMovementException(string message)
            : base(message)
        { }
    }
}

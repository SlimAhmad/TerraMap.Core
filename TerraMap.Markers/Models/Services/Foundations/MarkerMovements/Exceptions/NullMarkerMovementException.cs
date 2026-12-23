// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions
{
    internal class NullMarkerMovementException : Xeption
    {
        public NullMarkerMovementException(string message)
            : base(message)
        { }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions
{
    internal class MarkerMovementServiceException : Xeption
    {
        public MarkerMovementServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

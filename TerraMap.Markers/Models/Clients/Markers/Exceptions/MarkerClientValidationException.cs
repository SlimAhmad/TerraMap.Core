// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using Xeptions;

namespace TerraMap.Markers.Models.Clients.Markers.Exceptions
{
    public class MarkerClientValidationException : Xeption
    {
        public MarkerClientValidationException(string message, Xeption innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}

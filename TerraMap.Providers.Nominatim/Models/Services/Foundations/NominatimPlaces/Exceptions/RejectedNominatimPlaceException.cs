// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimPlaces.Exceptions
{
    public class RejectedNominatimPlaceException : Xeption
    {
        public RejectedNominatimPlaceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}

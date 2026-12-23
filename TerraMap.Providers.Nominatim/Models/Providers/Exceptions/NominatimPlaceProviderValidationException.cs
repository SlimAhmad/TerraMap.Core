// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.Places.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Nominatim.Models.Providers.Exceptions
{
    public class NominatimPlaceProviderValidationException : Xeption, IPlaceProviderValidationException
    {
        public NominatimPlaceProviderValidationException(
            string message,
            Xeption innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}

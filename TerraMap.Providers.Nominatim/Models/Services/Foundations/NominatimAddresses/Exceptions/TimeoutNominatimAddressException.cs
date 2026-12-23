// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimAddresses.Exceptions
{
    public class TimeoutNominatimAddressException : Xeption
    {
        public TimeoutNominatimAddressException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}

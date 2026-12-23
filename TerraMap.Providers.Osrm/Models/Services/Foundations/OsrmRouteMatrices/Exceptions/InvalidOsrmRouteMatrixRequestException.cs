// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRouteMatrices.Exceptions
{
    public class InvalidOsrmRouteMatrixRequestException : Xeption
    {
        public InvalidOsrmRouteMatrixRequestException(string message)
            : base(message)
        { }
    }
}

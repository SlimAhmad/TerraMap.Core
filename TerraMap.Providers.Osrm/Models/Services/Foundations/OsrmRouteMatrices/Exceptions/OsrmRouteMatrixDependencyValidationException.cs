// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRouteMatrices.Exceptions
{
    internal class OsrmRouteMatrixDependencyValidationException : Xeption
    {
        public OsrmRouteMatrixDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

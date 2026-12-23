// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions
{
    internal class OsrmRouteDependencyValidationException : Xeption
    {
        public OsrmRouteDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions
{
    public class NullValhallaRouteRequestException : Xeption
    {
        public NullValhallaRouteRequestException(string message)
            : base(message)
        { }
    }
}

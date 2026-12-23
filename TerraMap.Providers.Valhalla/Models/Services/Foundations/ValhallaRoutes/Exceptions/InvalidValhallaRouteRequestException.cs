// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions
{
    public class InvalidValhallaRouteRequestException : Xeption
    {
        public InvalidValhallaRouteRequestException(string message)
            : base(message)
        { }
    }
}

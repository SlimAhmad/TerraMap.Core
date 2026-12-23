// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Routes.Exceptions
{
    public class InvalidRouteRequestException : Xeption
    {
        public InvalidRouteRequestException(string message)
            : base(message)
        { }
    }
}

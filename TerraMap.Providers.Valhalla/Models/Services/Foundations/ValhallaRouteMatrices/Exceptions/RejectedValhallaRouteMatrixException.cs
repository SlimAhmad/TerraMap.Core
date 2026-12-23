// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRouteMatrices.Exceptions
{
    public class RejectedValhallaRouteMatrixException : Xeption
    {
        public RejectedValhallaRouteMatrixException(string message)
            : base(message)
        { }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Views.Models.Views.MapViews;

namespace TerraMap.Views.Services.Views.MapViews
{
    internal partial class MapViewService
    {
        private delegate ValueTask<MapView> ReturningMapViewFunction();

        private async ValueTask<MapView> TryCatch(
            ReturningMapViewFunction returningMapViewFunction,
            CancellationToken cancellationToken)
        {
            return await returningMapViewFunction();
        }
    }
}

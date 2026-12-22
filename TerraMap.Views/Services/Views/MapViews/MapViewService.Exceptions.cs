// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Views.Models.Views.MapViews;
using TerraMap.Views.Models.Views.MapViews.Exceptions;
using Xeptions;

namespace TerraMap.Views.Services.Views.MapViews
{
    internal partial class MapViewService
    {
        private delegate ValueTask<MapView> ReturningMapViewFunction();

        private async ValueTask<MapView> TryCatch(
            ReturningMapViewFunction returningMapViewFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningMapViewFunction();
            }
            catch (InvalidMapViewException invalidMapViewException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapViewException);
            }
            catch (NotFoundMapViewException notFoundMapViewException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundMapViewException);
            }
        }

        private async ValueTask<MapViewValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapViewValidationException =
                new MapViewValidationException(
                    message: "Map view validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapViewValidationException);

            return mapViewValidationException;
        }
    }
}

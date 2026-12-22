// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Clients.Capabilities.Exceptions;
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
            catch (CapabilityClientDependencyException capabilityClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    capabilityClientDependencyException.InnerException as Xeption);
            }
            catch (CapabilityClientServiceException capabilityClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    capabilityClientServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutMapViewException =
                    new TimeoutMapViewException(
                        message: "Failed map view timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapViewException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedMapViewServiceException =
                    new FailedMapViewServiceException(
                        message: "Failed map view service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapViewServiceException);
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

        private async ValueTask<MapViewDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapViewDependencyException =
                new MapViewDependencyException(
                    message: "Map view dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapViewDependencyException);

            return mapViewDependencyException;
        }

        private async ValueTask<MapViewServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapViewServiceException =
                new MapViewServiceException(
                    message: "Map view service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapViewServiceException);

            return mapViewServiceException;
        }
    }
}

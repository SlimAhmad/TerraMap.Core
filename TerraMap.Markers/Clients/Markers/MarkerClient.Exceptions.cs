// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Markers.Models.Clients.Markers.Exceptions;
using TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Clients.Markers
{
    public partial class MarkerClient
    {
        private delegate ValueTask ReturningNothingFunction();

        /// <summary>
        /// Runs one change at a time, so that the changes reach the map in order.
        /// </summary>
        private async ValueTask TryCatchAsync(
            ReturningNothingFunction returningNothingFunction,
            CancellationToken cancellationToken)
        {
            await this.markerSemaphore.WaitAsync(cancellationToken);

            try
            {
                await returningNothingFunction();
            }
            catch (MarkerOrchestrationDependencyValidationException
                markerOrchestrationDependencyValidationException)
            {
                throw CreateMarkerClientValidationException(
                    markerOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (MarkerOrchestrationDependencyException markerOrchestrationDependencyException)
            {
                throw CreateMarkerClientDependencyException(
                    markerOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (MarkerOrchestrationServiceException markerOrchestrationServiceException)
            {
                throw CreateMarkerClientDependencyException(
                    markerOrchestrationServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateMarkerClientServiceException(exception);
            }
            finally
            {
                this.markerSemaphore.Release();
            }
        }

        private static MarkerClientValidationException CreateMarkerClientValidationException(
            Xeption innerException)
        {
            return new MarkerClientValidationException(
                message: "Marker client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static MarkerClientDependencyException CreateMarkerClientDependencyException(
            Xeption innerException)
        {
            return new MarkerClientDependencyException(
                message: "Marker client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static MarkerClientServiceException CreateMarkerClientServiceException(Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new MarkerClientServiceException(
                message: "Marker client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimPlaces.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimPlaces
{
    internal partial class NominatimPlaceService
    {
        private delegate ValueTask<List<Place>> ReturningPlacesFunction();

        private async ValueTask<List<Place>> TryCatch(
            ReturningPlacesFunction returningPlacesFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningPlacesFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutNominatimPlaceException =
                    new TimeoutNominatimPlaceException(
                        message: "Failed Nominatim place timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutNominatimPlaceException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullNominatimPlaceRequestException nullNominatimPlaceRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullNominatimPlaceRequestException);
            }
            catch (InvalidNominatimPlaceRequestException invalidNominatimPlaceRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidNominatimPlaceRequestException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.BadRequest
                    or HttpStatusCode.UnprocessableEntity)
            {
                var rejectedNominatimPlaceException =
                    new RejectedNominatimPlaceException(
                        message: "Nominatim place request was rejected by the server, fix the errors and try again.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedNominatimPlaceException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedNominatimPlaceDependencyException =
                    new FailedNominatimPlaceDependencyException(
                        message: "Failed Nominatim place dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedNominatimPlaceDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedNominatimPlaceDependencyException =
                    new FailedNominatimPlaceDependencyException(
                        message: "Failed Nominatim place dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedNominatimPlaceDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedNominatimPlaceDependencyException =
                    new FailedNominatimPlaceDependencyException(
                        message: "Failed Nominatim place dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedNominatimPlaceDependencyException);
            }
            catch (Exception exception)
            {
                var failedNominatimPlaceServiceException =
                    new FailedNominatimPlaceServiceException(
                        message: "Failed Nominatim place service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedNominatimPlaceServiceException);
            }
        }

        private async ValueTask<NominatimPlaceValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var nominatimPlaceValidationException =
                new NominatimPlaceValidationException(
                    message: "Nominatim place validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimPlaceValidationException);

            return nominatimPlaceValidationException;
        }

        private async ValueTask<NominatimPlaceDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var nominatimPlaceDependencyValidationException =
                new NominatimPlaceDependencyValidationException(
                    message: "Nominatim place dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimPlaceDependencyValidationException);

            return nominatimPlaceDependencyValidationException;
        }

        private async ValueTask<NominatimPlaceDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var nominatimPlaceDependencyException =
                new NominatimPlaceDependencyException(
                    message: "Nominatim place dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(nominatimPlaceDependencyException);

            return nominatimPlaceDependencyException;
        }

        private async ValueTask<NominatimPlaceDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var nominatimPlaceDependencyException =
                new NominatimPlaceDependencyException(
                    message: "Nominatim place dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimPlaceDependencyException);

            return nominatimPlaceDependencyException;
        }

        private async ValueTask<NominatimPlaceServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var nominatimPlaceServiceException =
                new NominatimPlaceServiceException(
                    message: "Nominatim place service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimPlaceServiceException);

            return nominatimPlaceServiceException;
        }
    }
}

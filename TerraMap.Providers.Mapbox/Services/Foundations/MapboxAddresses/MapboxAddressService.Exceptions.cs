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
using TerraMap.Abstractions.Addresses;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxAddresses.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxAddresses
{
    internal partial class MapboxAddressService
    {
        private delegate ValueTask<List<Address>> ReturningAddressesFunction();

        private async ValueTask<List<Address>> TryCatch(
            ReturningAddressesFunction returningAddressesFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningAddressesFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutMapboxAddressException =
                    new TimeoutMapboxAddressException(
                        message: "Failed Mapbox address timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapboxAddressException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMapboxAddressRequestException nullMapboxAddressRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxAddressRequestException);
            }
            catch (InvalidMapboxAddressRequestException invalidMapboxAddressRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxAddressRequestException);
            }
            catch (RejectedMapboxAddressException rejectedMapboxAddressException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxAddressException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedMapboxAddressDependencyException =
                    new FailedMapboxAddressDependencyException(
                        message: "Failed Mapbox address dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedMapboxAddressDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedMapboxAddressDependencyException =
                    new FailedMapboxAddressDependencyException(
                        message: "Failed Mapbox address dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxAddressDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedMapboxAddressDependencyException =
                    new FailedMapboxAddressDependencyException(
                        message: "Failed Mapbox address dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxAddressDependencyException);
            }
            catch (Exception exception)
            {
                var failedMapboxAddressServiceException =
                    new FailedMapboxAddressServiceException(
                        message: "Failed Mapbox address service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapboxAddressServiceException);
            }
        }

        private async ValueTask<MapboxAddressValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxAddressValidationException =
                new MapboxAddressValidationException(
                    message: "Mapbox address validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxAddressValidationException);

            return mapboxAddressValidationException;
        }

        private async ValueTask<MapboxAddressDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxAddressDependencyValidationException =
                new MapboxAddressDependencyValidationException(
                    message: "Mapbox address dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxAddressDependencyValidationException);

            return mapboxAddressDependencyValidationException;
        }

        private async ValueTask<MapboxAddressDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxAddressDependencyException =
                new MapboxAddressDependencyException(
                    message: "Mapbox address dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(mapboxAddressDependencyException);

            return mapboxAddressDependencyException;
        }

        private async ValueTask<MapboxAddressDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxAddressDependencyException =
                new MapboxAddressDependencyException(
                    message: "Mapbox address dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxAddressDependencyException);

            return mapboxAddressDependencyException;
        }

        private async ValueTask<MapboxAddressServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapboxAddressServiceException =
                new MapboxAddressServiceException(
                    message: "Mapbox address service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxAddressServiceException);

            return mapboxAddressServiceException;
        }
    }
}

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
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimAddresses.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimAddresses
{
    internal partial class NominatimAddressService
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

                var timeoutNominatimAddressException =
                    new TimeoutNominatimAddressException(
                        message: "Failed Nominatim address timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutNominatimAddressException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullNominatimAddressRequestException nullNominatimAddressRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullNominatimAddressRequestException);
            }
            catch (InvalidNominatimAddressRequestException invalidNominatimAddressRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidNominatimAddressRequestException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.BadRequest
                    or HttpStatusCode.UnprocessableEntity)
            {
                var rejectedNominatimAddressException =
                    new RejectedNominatimAddressException(
                        message: "Nominatim address request was rejected by the server, fix the errors and try again.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedNominatimAddressException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedNominatimAddressDependencyException =
                    new FailedNominatimAddressDependencyException(
                        message: "Failed Nominatim address dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedNominatimAddressDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedNominatimAddressDependencyException =
                    new FailedNominatimAddressDependencyException(
                        message: "Failed Nominatim address dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedNominatimAddressDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedNominatimAddressDependencyException =
                    new FailedNominatimAddressDependencyException(
                        message: "Failed Nominatim address dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedNominatimAddressDependencyException);
            }
            catch (Exception exception)
            {
                var failedNominatimAddressServiceException =
                    new FailedNominatimAddressServiceException(
                        message: "Failed Nominatim address service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedNominatimAddressServiceException);
            }
        }

        private async ValueTask<NominatimAddressValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var nominatimAddressValidationException =
                new NominatimAddressValidationException(
                    message: "Nominatim address validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimAddressValidationException);

            return nominatimAddressValidationException;
        }

        private async ValueTask<NominatimAddressDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var nominatimAddressDependencyValidationException =
                new NominatimAddressDependencyValidationException(
                    message: "Nominatim address dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimAddressDependencyValidationException);

            return nominatimAddressDependencyValidationException;
        }

        private async ValueTask<NominatimAddressDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var nominatimAddressDependencyException =
                new NominatimAddressDependencyException(
                    message: "Nominatim address dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(nominatimAddressDependencyException);

            return nominatimAddressDependencyException;
        }

        private async ValueTask<NominatimAddressDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var nominatimAddressDependencyException =
                new NominatimAddressDependencyException(
                    message: "Nominatim address dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimAddressDependencyException);

            return nominatimAddressDependencyException;
        }

        private async ValueTask<NominatimAddressServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var nominatimAddressServiceException =
                new NominatimAddressServiceException(
                    message: "Nominatim address service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimAddressServiceException);

            return nominatimAddressServiceException;
        }
    }
}

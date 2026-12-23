// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Addresses.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.Addresses
{
    internal partial class AddressService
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

                var timeoutAddressException =
                    new TimeoutAddressException(
                        message: "Failed address timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutAddressException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullAddressRequestException nullAddressRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullAddressRequestException);
            }
            catch (InvalidAddressRequestException invalidAddressRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidAddressRequestException);
            }
            catch (NotSupportedAddressException notSupportedAddressException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedAddressException);
            }
            catch (Exception exception)
                when (exception is IAddressProviderValidationException)
            {
                var rejectedAddressException =
                    new RejectedAddressException(
                        message: "Address request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedAddressException);
            }
            catch (Exception exception)
                when (exception is IAddressProviderDependencyException or IAddressProviderServiceException)
            {
                var failedAddressDependencyException =
                    new FailedAddressDependencyException(
                        message: "Failed address dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedAddressDependencyException);
            }
            catch (Exception exception)
            {
                var failedAddressServiceException =
                    new FailedAddressServiceException(
                        message: "Failed address service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedAddressServiceException);
            }
        }

        private async ValueTask<AddressValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var addressValidationException =
                new AddressValidationException(
                    message: "Address validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(addressValidationException);

            return addressValidationException;
        }

        private async ValueTask<AddressDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var addressDependencyValidationException =
                new AddressDependencyValidationException(
                    message: "Address dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(addressDependencyValidationException);

            return addressDependencyValidationException;
        }

        private async ValueTask<AddressDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var addressDependencyException =
                new AddressDependencyException(
                    message: "Address dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(addressDependencyException);

            return addressDependencyException;
        }

        private async ValueTask<AddressServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var addressServiceException =
                new AddressServiceException(
                    message: "Address service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(addressServiceException);

            return addressServiceException;
        }
    }
}

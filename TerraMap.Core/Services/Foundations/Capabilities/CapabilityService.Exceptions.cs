// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Core.Models.Services.Foundations.Capabilities.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.Capabilities
{
    internal partial class CapabilityService
    {
        private delegate ValueTask<MapCapabilities> ReturningMapCapabilitiesFunction();

        private async ValueTask<MapCapabilities> TryCatch(
            ReturningMapCapabilitiesFunction returningMapCapabilitiesFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningMapCapabilitiesFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutCapabilityException =
                    new TimeoutCapabilityException(
                        message: "Failed capability timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutCapabilityException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
        }

        private async ValueTask<CapabilityDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var capabilityDependencyException =
                new CapabilityDependencyException(
                    message: "Capability dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(capabilityDependencyException);

            return capabilityDependencyException;
        }
    }
}

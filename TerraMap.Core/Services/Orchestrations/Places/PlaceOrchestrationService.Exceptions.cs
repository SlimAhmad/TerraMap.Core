// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Places.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.Places.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Orchestrations.Places
{
    internal partial class PlaceOrchestrationService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (AddressValidationException addressValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    addressValidationException.InnerException as Xeption);
            }
            catch (AddressDependencyValidationException addressDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    addressDependencyValidationException.InnerException as Xeption);
            }
            catch (PlaceValidationException placeValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    placeValidationException.InnerException as Xeption);
            }
            catch (PlaceDependencyValidationException placeDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    placeDependencyValidationException.InnerException as Xeption);
            }
        }

        private async ValueTask<PlaceOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var placeOrchestrationDependencyValidationException =
                new PlaceOrchestrationDependencyValidationException(
                    message: "Place orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(placeOrchestrationDependencyValidationException);

            return placeOrchestrationDependencyValidationException;
        }
    }
}

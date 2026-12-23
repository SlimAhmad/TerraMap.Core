// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaOptimizedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaOptimizedRoutes
{
    internal partial class ValhallaOptimizedRouteService
    {
        private delegate ValueTask<OptimizedRoute> ReturningOptimizedRouteFunction();

        private async ValueTask<OptimizedRoute> TryCatch(
            ReturningOptimizedRouteFunction returningOptimizedRouteFunction)
        {
            try
            {
                return await returningOptimizedRouteFunction();
            }
            catch (NullValhallaOptimizedRouteRequestException nullValhallaOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullValhallaOptimizedRouteRequestException);
            }
            catch (InvalidValhallaOptimizedRouteRequestException invalidValhallaOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidValhallaOptimizedRouteRequestException);
            }
            catch (RejectedValhallaOptimizedRouteException rejectedValhallaOptimizedRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedValhallaOptimizedRouteException);
            }
        }

        private async ValueTask<ValhallaOptimizedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var valhallaOptimizedRouteValidationException =
                new ValhallaOptimizedRouteValidationException(
                    message: "Valhalla optimized route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaOptimizedRouteValidationException);

            return valhallaOptimizedRouteValidationException;
        }

        private async ValueTask<ValhallaOptimizedRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var valhallaOptimizedRouteDependencyValidationException =
                new ValhallaOptimizedRouteDependencyValidationException(
                    message: "Valhalla optimized route dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaOptimizedRouteDependencyValidationException);

            return valhallaOptimizedRouteDependencyValidationException;
        }
    }
}

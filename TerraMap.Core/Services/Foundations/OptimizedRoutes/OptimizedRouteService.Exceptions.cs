// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.OptimizedRoutes
{
    internal partial class OptimizedRouteService
    {
        private delegate ValueTask<OptimizedRoute> ReturningOptimizedRouteFunction();

        private async ValueTask<OptimizedRoute> TryCatch(
            ReturningOptimizedRouteFunction returningOptimizedRouteFunction)
        {
            try
            {
                return await returningOptimizedRouteFunction();
            }
            catch (NullOptimizedRouteRequestException nullOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOptimizedRouteRequestException);
            }
            catch (InvalidOptimizedRouteRequestException invalidOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOptimizedRouteRequestException);
            }
            catch (NotSupportedOptimizedRouteException notSupportedOptimizedRouteException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedOptimizedRouteException);
            }
            catch (NotFoundOptimizedRouteException notFoundOptimizedRouteException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundOptimizedRouteException);
            }
        }

        private async ValueTask<OptimizedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var optimizedRouteValidationException =
                new OptimizedRouteValidationException(
                    message: "Optimized route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(optimizedRouteValidationException);

            return optimizedRouteValidationException;
        }
    }
}

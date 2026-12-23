// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.MatchedRoutes
{
    internal partial class MatchedRouteService
    {
        private delegate ValueTask<List<MatchedRoute>> ReturningMatchedRoutesFunction();

        private async ValueTask<List<MatchedRoute>> TryCatch(
            ReturningMatchedRoutesFunction returningMatchedRoutesFunction)
        {
            try
            {
                return await returningMatchedRoutesFunction();
            }
            catch (NullMatchedRouteRequestException nullMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMatchedRouteRequestException);
            }
            catch (InvalidMatchedRouteRequestException invalidMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMatchedRouteRequestException);
            }
            catch (NotSupportedMatchedRouteException notSupportedMatchedRouteException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedMatchedRouteException);
            }
            catch (NotFoundMatchedRouteException notFoundMatchedRouteException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundMatchedRouteException);
            }
        }

        private async ValueTask<MatchedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var matchedRouteValidationException =
                new MatchedRouteValidationException(
                    message: "Matched route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(matchedRouteValidationException);

            return matchedRouteValidationException;
        }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Abstractions.PlaceSuggestions.Exceptions;
using TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.PlaceSuggestions
{
    internal partial class PlaceSuggestionService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(
            ReturningFunction<T> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (NullPlaceSuggestionRequestException nullPlaceSuggestionRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullPlaceSuggestionRequestException);
            }
            catch (InvalidPlaceSuggestionRequestException invalidPlaceSuggestionRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidPlaceSuggestionRequestException);
            }
            catch (NotSupportedPlaceSuggestionException notSupportedPlaceSuggestionException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedPlaceSuggestionException);
            }
        }

        private async ValueTask<PlaceSuggestionValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var placeSuggestionValidationException =
                new PlaceSuggestionValidationException(
                    message: "Place suggestion validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(placeSuggestionValidationException);

            return placeSuggestionValidationException;
        }
    }
}

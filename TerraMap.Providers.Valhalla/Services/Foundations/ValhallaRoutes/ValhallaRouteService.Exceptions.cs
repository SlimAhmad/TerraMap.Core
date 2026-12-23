// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRoutes
{
    internal partial class ValhallaRouteService
    {
        private delegate ValueTask<List<Route>> ReturningRoutesFunction();

        private async ValueTask<List<Route>> TryCatch(
            ReturningRoutesFunction returningRoutesFunction)
        {
            try
            {
                return await returningRoutesFunction();
            }
            catch (NullValhallaRouteRequestException nullValhallaRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullValhallaRouteRequestException);
            }
            catch (InvalidValhallaRouteRequestException invalidValhallaRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidValhallaRouteRequestException);
            }
            catch (RejectedValhallaRouteException rejectedValhallaRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedValhallaRouteException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedValhallaRouteDependencyException =
                    new FailedValhallaRouteDependencyException(
                        message: "Failed Valhalla route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedValhallaRouteDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedValhallaRouteDependencyException =
                    new FailedValhallaRouteDependencyException(
                        message: "Failed Valhalla route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedValhallaRouteDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedValhallaRouteDependencyException =
                    new FailedValhallaRouteDependencyException(
                        message: "Failed Valhalla route dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedValhallaRouteDependencyException);
            }
        }

        private async ValueTask<ValhallaRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var valhallaRouteValidationException =
                new ValhallaRouteValidationException(
                    message: "Valhalla route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaRouteValidationException);

            return valhallaRouteValidationException;
        }

        private async ValueTask<ValhallaRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var valhallaRouteDependencyValidationException =
                new ValhallaRouteDependencyValidationException(
                    message: "Valhalla route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaRouteDependencyValidationException);

            return valhallaRouteDependencyValidationException;
        }

        private async ValueTask<ValhallaRouteDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var valhallaRouteDependencyException =
                new ValhallaRouteDependencyException(
                    message: "Valhalla route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(valhallaRouteDependencyException);

            return valhallaRouteDependencyException;
        }

        private async ValueTask<ValhallaRouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var valhallaRouteDependencyException =
                new ValhallaRouteDependencyException(
                    message: "Valhalla route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaRouteDependencyException);

            return valhallaRouteDependencyException;
        }
    }
}

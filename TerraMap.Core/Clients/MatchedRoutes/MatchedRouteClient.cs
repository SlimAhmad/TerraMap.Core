// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Core.Models.Clients.MatchedRoutes.Exceptions;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;
using TerraMap.Core.Services.Foundations.MatchedRoutes;
using Xeptions;

namespace TerraMap.Core.Clients.MatchedRoutes
{
    internal class MatchedRouteClient : IMatchedRouteClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public MatchedRouteClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<List<MatchedRoute>> RetrieveMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(matchedRouteService =>
                matchedRouteService.RetrieveMatchedRoutesAsync(matchedRouteRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IMatchedRouteService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IMatchedRouteService matchedRouteService =
                    serviceScope.ServiceProvider.GetRequiredService<IMatchedRouteService>();

                return await returningFunction(matchedRouteService);
            }
            catch (MatchedRouteValidationException matchedRouteValidationException)
            {
                throw CreateMatchedRouteClientValidationException(
                    matchedRouteValidationException.InnerException as Xeption);
            }
            catch (MatchedRouteDependencyValidationException matchedRouteDependencyValidationException)
            {
                throw CreateMatchedRouteClientValidationException(
                    matchedRouteDependencyValidationException.InnerException as Xeption);
            }
            catch (MatchedRouteDependencyException matchedRouteDependencyException)
            {
                throw CreateMatchedRouteClientDependencyException(
                    matchedRouteDependencyException.InnerException as Xeption);
            }
            catch (MatchedRouteServiceException matchedRouteServiceException)
            {
                throw CreateMatchedRouteClientDependencyException(
                    matchedRouteServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateMatchedRouteClientServiceException(exception);
            }
        }

        private static MatchedRouteClientValidationException CreateMatchedRouteClientValidationException(
            Xeption innerException)
        {
            return new MatchedRouteClientValidationException(
                message: "Matched route client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static MatchedRouteClientDependencyException CreateMatchedRouteClientDependencyException(
            Xeption innerException)
        {
            return new MatchedRouteClientDependencyException(
                message: "Matched route client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static MatchedRouteClientServiceException CreateMatchedRouteClientServiceException(Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new MatchedRouteClientServiceException(
                message: "Matched route client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}

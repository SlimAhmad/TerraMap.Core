// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Com.Mapbox.Api.Directions.V5.Models;
using Com.Mapbox.Navigation.Base.Route;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed class RoutesCallback : Java.Lang.Object, INavigationRouterCallback
    {
        internal TaskCompletionSource<MapboxRoutesAnswer> Answer { get; } =
            MapboxCall.CreateAnswer<MapboxRoutesAnswer>();

        public void OnRoutesReady(IList<NavigationRoute> routes, string routerOrigin) =>
            Answer.TrySetResult(new MapboxRoutesAnswer { Code = "Ok", NavigationRoutes = routes });

        public void OnCanceled(RouteOptions routeOptions, string routerOrigin) =>
            Answer.TrySetCanceled();

        // The first reason is Mapbox's server. The others are maps stored on the phone.
        public void OnFailure(IList<RouterFailure> reasons, RouteOptions routeOptions)
        {
            RouterFailure routerFailure = reasons.FirstOrDefault();

            switch (routerFailure?.Type)
            {
                case IRouterFailureType.RouteCreationError:
                    SetRejection(code: "NoRoute", routerFailure.Message);
                    break;

                case IRouterFailureType.InputError:
                    SetRejection(code: "InvalidInput", routerFailure.Message);
                    break;

                case IRouterFailureType.AuthenticationError:
                    SetError(routerFailure, HttpStatusCode.Unauthorized);
                    break;

                case IRouterFailureType.ThrottlingError:
                    SetError(routerFailure, HttpStatusCode.TooManyRequests);
                    break;

                case IRouterFailureType.NetworkError:
                    SetError(routerFailure, statusCode: null);
                    break;

                default:
                    SetError(routerFailure, HttpStatusCode.BadGateway);
                    break;
            }
        }

        private void SetRejection(string code, string message) =>
            Answer.TrySetResult(new MapboxRoutesAnswer { Code = code, Message = message });

        private void SetError(RouterFailure routerFailure, HttpStatusCode? statusCode)
        {
            Exception innerException = routerFailure?.Throwable;

            Answer.TrySetException(new HttpRequestException(
                message: routerFailure?.Message ?? "Mapbox gave no routes and no reason.",
                inner: innerException,
                statusCode));
        }
    }
}

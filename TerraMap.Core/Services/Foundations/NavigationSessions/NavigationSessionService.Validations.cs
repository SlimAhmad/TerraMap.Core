// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions;

namespace TerraMap.Core.Services.Foundations.NavigationSessions
{
    internal partial class NavigationSessionService
    {
        private static void ValidateNavigationRequestOnStart(NavigationRequest navigationRequest)
        {
            if (navigationRequest is null)
            {
                throw new NullNavigationSessionException(message: "Navigation request is null.");
            }

            Validate(
                (Rule: IsInvalid(navigationRequest.Waypoints), Parameter: nameof(NavigationRequest.Waypoints)));
        }

        private static void ValidateNavigationSessionId(Guid navigationSessionId)
        {
            Validate(
                (Rule: IsInvalid(navigationSessionId), Parameter: nameof(NavigationSession.Id)));
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static dynamic IsInvalid(List<Coordinate> waypoints) => new
        {
            Condition = waypoints is null || waypoints.Count is 0 || waypoints.All(IsValid) is false,

            Message = "At least one coordinate with latitude between -90 and 90 " +
                "and longitude between -180 and 180 is required"
        };

        private static bool IsValid(Coordinate coordinate) =>
            coordinate is { Latitude: >= -90 and <= 90, Longitude: >= -180 and <= 180 };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidNavigationSessionException =
                new InvalidNavigationSessionException(
                    message: "Navigation session is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidNavigationSessionException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidNavigationSessionException.ThrowIfContainsErrors();
        }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;

namespace TerraMap.Core.Services.Foundations.FleetPlans
{
    internal partial class FleetPlanService
    {
        private const int MinimumPriority = 0;
        private const int MaximumPriority = 100;

        private static void ValidateFleetPlanRequestOnRetrieve(FleetPlanRequest fleetPlanRequest)
        {
            ValidateFleetPlanRequestIsNotNull(fleetPlanRequest);

            Validate(
                (Rule: IsInvalid(fleetPlanRequest.Vehicles), Parameter: nameof(FleetPlanRequest.Vehicles)),
                (Rule: IsInvalid(fleetPlanRequest.Jobs), Parameter: nameof(FleetPlanRequest.Jobs)));

            int? measureCount = GetMeasureCount(fleetPlanRequest);

            IEnumerable<(dynamic Rule, string Parameter)> vehicleValidations =
                fleetPlanRequest.Vehicles.SelectMany((_, index) =>
                    CreateVehicleValidations(fleetPlanRequest, index, measureCount));

            IEnumerable<(dynamic Rule, string Parameter)> jobValidations =
                fleetPlanRequest.Jobs.SelectMany((_, index) =>
                    CreateJobValidations(fleetPlanRequest, index, measureCount));

            Validate([.. vehicleValidations, .. jobValidations]);
        }

        private static void ValidateFleetPlanRequestIsNotNull(FleetPlanRequest fleetPlanRequest)
        {
            if (fleetPlanRequest is null)
            {
                throw new NullFleetPlanRequestException(message: "Fleet plan request is null.");
            }
        }

        private static void ValidateFleetPlanRequestIsSupported(
            FleetPlanRequest fleetPlanRequest,
            FleetPlanCapabilities fleetPlanCapabilities)
        {
            if (fleetPlanCapabilities is null)
            {
                throw new NotSupportedFleetPlanException(
                    message: "Fleet plans are not supported, no fleet plan provider is registered.");
            }

            // With a route matrix, the provider doesn't need to know the way to travel.
            FleetVehicle unsupportedVehicle = fleetPlanRequest.Vehicles.Find(vehicle =>
                vehicle.RouteMatrixIndex is null
                    && fleetPlanCapabilities.Profiles.Contains(vehicle.Profile) is false);

            if (unsupportedVehicle is not null)
            {
                throw new NotSupportedFleetPlanException(
                    message: $"Route profile {unsupportedVehicle.Profile} is not supported by the provider.");
            }

            if (fleetPlanRequest.Vehicles.Count > fleetPlanCapabilities.MaximumVehicleCount)
            {
                throw new NotSupportedFleetPlanException(
                    message: $"{fleetPlanRequest.Vehicles.Count} vehicles are not supported, " +
                        $"the provider supports up to {fleetPlanCapabilities.MaximumVehicleCount}.");
            }

            if (fleetPlanRequest.Jobs.Count > fleetPlanCapabilities.MaximumJobCount)
            {
                throw new NotSupportedFleetPlanException(
                    message: $"{fleetPlanRequest.Jobs.Count} jobs are not supported, " +
                        $"the provider supports up to {fleetPlanCapabilities.MaximumJobCount}.");
            }

            ValidateBreaksAreSupported(fleetPlanRequest, fleetPlanCapabilities);
            ValidateRouteMatricesAreSupported(fleetPlanRequest, fleetPlanCapabilities);
        }

        private static void ValidateBreaksAreSupported(
            FleetPlanRequest fleetPlanRequest,
            FleetPlanCapabilities fleetPlanCapabilities)
        {
            bool isBreakUsed = fleetPlanRequest.Vehicles.Exists(vehicle => vehicle.Breaks is { Count: > 0 });

            if (isBreakUsed && fleetPlanCapabilities.IsBreaksSupported is false)
            {
                throw new NotSupportedFleetPlanException(
                    message: "Breaks are not supported by the provider.");
            }
        }

        private static void ValidateRouteMatricesAreSupported(
            FleetPlanRequest fleetPlanRequest,
            FleetPlanCapabilities fleetPlanCapabilities)
        {
            bool isRouteMatrixUsed =
                fleetPlanRequest.Vehicles.Exists(vehicle => vehicle.RouteMatrixIndex is not null);

            if (isRouteMatrixUsed && fleetPlanCapabilities.IsRouteMatricesSupported is false)
            {
                throw new NotSupportedFleetPlanException(
                    message: "Vehicle limits are not supported by the provider, " +
                        "because it can't use route matrices.");
            }
        }

        private static (dynamic Rule, string Parameter)[] CreateVehicleValidations(
            FleetPlanRequest fleetPlanRequest,
            int index,
            int? measureCount)
        {
            FleetVehicle vehicle = fleetPlanRequest.Vehicles[index];
            string parameter = $"{nameof(FleetPlanRequest.Vehicles)}[{index}]";

            return
            [
                (Rule: IsInvalidId(vehicle.Id, fleetPlanRequest.Vehicles.Select(other => other.Id)),
                    Parameter: $"{parameter}.{nameof(FleetVehicle.Id)}"),

                (Rule: IsMissing(vehicle.Start, vehicle.End, "A start or an end is required"),
                    Parameter: parameter),

                (Rule: IsInvalid(vehicle.Start), Parameter: $"{parameter}.{nameof(FleetVehicle.Start)}"),
                (Rule: IsInvalid(vehicle.End), Parameter: $"{parameter}.{nameof(FleetVehicle.End)}"),
                (Rule: IsInvalid(vehicle.Profile), Parameter: $"{parameter}.{nameof(FleetVehicle.Profile)}"),

                (Rule: IsInvalid(vehicle.WorkingHours),
                    Parameter: $"{parameter}.{nameof(FleetVehicle.WorkingHours)}"),

                (Rule: IsInvalid(vehicle.Breaks, vehicle.WorkingHours),
                    Parameter: $"{parameter}.{nameof(FleetVehicle.Breaks)}"),

                (Rule: IsInvalidIndex(vehicle.RouteMatrixIndex, fleetPlanRequest.RouteMatrices),
                    Parameter: $"{parameter}.{nameof(FleetVehicle.RouteMatrixIndex)}"),

                (Rule: IsInvalidLoad(vehicle.Capacities, measureCount, isRequired: IsLoadUsed(fleetPlanRequest)),
                    Parameter: $"{parameter}.{nameof(FleetVehicle.Capacities)}"),

                (Rule: IsInvalid(vehicle.Skills), Parameter: $"{parameter}.{nameof(FleetVehicle.Skills)}"),

                (Rule: IsInvalid(vehicle.MaximumStopCount),
                    Parameter: $"{parameter}.{nameof(FleetVehicle.MaximumStopCount)}")
            ];
        }

        private static (dynamic Rule, string Parameter)[] CreateJobValidations(
            FleetPlanRequest fleetPlanRequest,
            int index,
            int? measureCount)
        {
            FleetJob job = fleetPlanRequest.Jobs[index];
            string parameter = $"{nameof(FleetPlanRequest.Jobs)}[{index}]";

            return
            [
                (Rule: IsInvalidId(job.Id, fleetPlanRequest.Jobs.Select(other => other.Id)),
                    Parameter: $"{parameter}.{nameof(FleetJob.Id)}"),

                (Rule: IsMissing(job.Pickup, job.Delivery, "A pickup or a delivery is required"),
                    Parameter: parameter),

                (Rule: IsInvalid(job.Pickup), Parameter: $"{parameter}.{nameof(FleetJob.Pickup)}"),
                (Rule: IsInvalid(job.Delivery), Parameter: $"{parameter}.{nameof(FleetJob.Delivery)}"),

                (Rule: IsInvalidLoad(job.Amounts, measureCount, isRequired: false),
                    Parameter: $"{parameter}.{nameof(FleetJob.Amounts)}"),

                (Rule: IsInvalid(job.Skills), Parameter: $"{parameter}.{nameof(FleetJob.Skills)}"),
                (Rule: IsInvalidPriority(job.Priority), Parameter: $"{parameter}.{nameof(FleetJob.Priority)}")
            ];
        }

        private static bool IsLoadUsed(FleetPlanRequest fleetPlanRequest) =>
            fleetPlanRequest.Jobs.Any(job => job.Amounts is not null);

        // Every load is a list of the same measures, so the first one tells how many there are.
        private static int? GetMeasureCount(FleetPlanRequest fleetPlanRequest)
        {
            return fleetPlanRequest.Vehicles.Select(vehicle => vehicle.Capacities)
                .Concat(fleetPlanRequest.Jobs.Select(job => job.Amounts))
                    .FirstOrDefault(load => load is not null)?.Count;
        }

        private static dynamic IsInvalid(List<FleetVehicle> vehicles) => new
        {
            Condition = vehicles is not { Count: > 0 } || vehicles.Contains(null),
            Message = "At least 1 vehicle is required"
        };

        private static dynamic IsInvalid(List<FleetJob> jobs) => new
        {
            Condition = jobs is not { Count: > 0 } || jobs.Contains(null),
            Message = "At least 1 job is required"
        };

        private static dynamic IsInvalidId(string id, IEnumerable<string> ids) => new
        {
            Condition = string.IsNullOrWhiteSpace(id) || ids.Count(otherId => otherId == id) > 1,
            Message = "A name that no other one has is required"
        };

        private static dynamic IsMissing(object first, object second, string message) => new
        {
            Condition = first is null && second is null,
            Message = message
        };

        private static dynamic IsInvalid(Coordinate coordinate) => new
        {
            Condition = coordinate is not null && IsInWorld(coordinate) is false,
            Message = "Latitude must be between -90 and 90, and longitude between -180 and 180"
        };

        private static dynamic IsInvalid(RouteProfile routeProfile) => new
        {
            Condition = Enum.IsDefined(routeProfile) is false,
            Message = "Value is not recognized"
        };

        private static dynamic IsInvalid(TimeWindow timeWindow) => new
        {
            Condition = IsInOrder(timeWindow) is false,
            Message = "An end that is after the start is required"
        };

        private static dynamic IsInvalid(List<FleetBreak> fleetBreaks, TimeWindow workingHours) => new
        {
            Condition = IsInOrder(workingHours)
                && fleetBreaks?.TrueForAll(fleetBreak => IsPossible(fleetBreak, workingHours)) is false,

            Message = "A duration of more than 0 that fits in the working hours is required, and time windows " +
                "that end after they start, with at least one in the working hours"
        };

        private static dynamic IsInvalidIndex(int? routeMatrixIndex, List<RouteMatrix> routeMatrices) => new
        {
            Condition = routeMatrixIndex < 0 || routeMatrixIndex >= (routeMatrices?.Count ?? 0),
            Message = "Value must be the position of a route matrix"
        };

        private static dynamic IsInvalidLoad(List<int> load, int? measureCount, bool isRequired) => new
        {
            Condition = load is null
                ? isRequired
                : load.Count != measureCount || load.Exists(measure => measure < 0),

            Message = "Values of 0 or more are required, for the same measures in all vehicles and jobs"
        };

        private static dynamic IsInvalid(List<string> skills) => new
        {
            Condition = skills is not null && skills.Exists(string.IsNullOrWhiteSpace),
            Message = "Names are required"
        };

        private static dynamic IsInvalid(int? maximumStopCount) => new
        {
            Condition = maximumStopCount < 1,
            Message = "Value must be 1 or more"
        };

        private static dynamic IsInvalidPriority(int priority) => new
        {
            Condition = priority is < MinimumPriority or > MaximumPriority,
            Message = $"Value must be between {MinimumPriority} and {MaximumPriority}"
        };

        private static dynamic IsInvalid(FleetStop fleetStop) => new
        {
            Condition = fleetStop is not null && IsPossible(fleetStop) is false,

            Message = "A location in the world, a service duration of 0 or more " +
                "and time windows that end after they start are required"
        };

        private static bool IsPossible(FleetStop fleetStop)
        {
            return IsInWorld(fleetStop.Location)
                && fleetStop.ServiceDuration >= TimeSpan.Zero
                && (fleetStop.TimeWindows is null || fleetStop.TimeWindows.TrueForAll(IsInOrder));
        }

        private static bool IsPossible(FleetBreak fleetBreak, TimeWindow workingHours)
        {
            if (fleetBreak is null
                || fleetBreak.Duration <= TimeSpan.Zero
                || fleetBreak.Duration > workingHours.End - workingHours.Start)
            {
                return false;
            }

            DateTimeOffset latestStart = workingHours.End - fleetBreak.Duration;

            return fleetBreak.TimeWindows is not { Count: > 0 } timeWindows
                || (timeWindows.TrueForAll(IsInOrder)
                    && timeWindows.Exists(timeWindow =>
                        timeWindow.Start <= latestStart && timeWindow.End >= workingHours.Start));
        }

        private static bool IsInOrder(TimeWindow timeWindow) =>
            timeWindow is not null && timeWindow.Start < timeWindow.End;

        private static bool IsInWorld(Coordinate coordinate)
        {
            return coordinate is not null
                && coordinate.Latitude is >= -90 and <= 90
                && coordinate.Longitude is >= -180 and <= 180;
        }

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidFleetPlanRequestException =
                new InvalidFleetPlanRequestException(
                    message: "Fleet plan request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidFleetPlanRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidFleetPlanRequestException.ThrowIfContainsErrors();
        }
    }
}

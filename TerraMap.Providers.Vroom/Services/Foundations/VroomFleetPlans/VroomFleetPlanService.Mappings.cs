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
using TerraMap.Providers.Vroom.Models.Brokers.Vrooms;

namespace TerraMap.Providers.Vroom.Services.Foundations.VroomFleetPlans
{
    internal partial class VroomFleetPlanService
    {
        private const int SuccessCode = 0;
        private const int InputErrorCode = 2;
        private const int TooLargeErrorCode = 4;
        private const string StartStepType = "start";
        private const string PickupStepType = "pickup";
        private const string EndStepType = "end";
        private const string BreakStepType = "break";
        private const double PolylineFactor = 1e5;

        // VROOM wants numbers for vehicles, jobs and skills, so it gets their places in the request.
        private static VroomPlanRequest MapToVroomPlanRequest(FleetPlanRequest fleetPlanRequest)
        {
            List<string> skills = GetSkills(fleetPlanRequest);
            Dictionary<(double, double), int> locationIndexes = GetLocationIndexes(fleetPlanRequest);

            return new VroomPlanRequest
            {
                Vehicles = fleetPlanRequest.Vehicles.Index()
                    .Select(vehicle => MapToVroomVehicle(vehicle.Item, vehicle.Index, skills, locationIndexes))
                        .ToList(),

                Jobs = fleetPlanRequest.Jobs.Index()
                    .Where(job => IsShipment(job.Item) is false)
                        .Select(job => MapToVroomJob(job.Item, job.Index, skills, locationIndexes))
                            .ToList(),

                Shipments = fleetPlanRequest.Jobs.Index()
                    .Where(job => IsShipment(job.Item))
                        .Select(job => MapToVroomShipment(job.Item, job.Index, skills, locationIndexes))
                            .ToList(),

                Matrices = MapToVroomMatrices(fleetPlanRequest),

                // VROOM draws lines with its own routing server, which doesn't know the matrices.
                Options = new VroomOptions { G = fleetPlanRequest.RouteMatrices is null }
            };
        }

        // Null if the request has no route matrices, and then VROOM finds the travel times by the positions.
        private static Dictionary<(double, double), int> GetLocationIndexes(FleetPlanRequest fleetPlanRequest)
        {
            if (fleetPlanRequest.RouteMatrices is null)
            {
                return null;
            }

            var locationIndexes = new Dictionary<(double, double), int>();

            foreach ((int index, Coordinate location) in fleetPlanRequest.Locations.Index())
            {
                locationIndexes.TryAdd((location.Latitude, location.Longitude), index);
            }

            return locationIndexes;
        }

        private static int? MapToLocationIndex(
            Coordinate coordinate,
            Dictionary<(double, double), int> locationIndexes)
        {
            return coordinate is null || locationIndexes is null
                ? null
                : locationIndexes[(coordinate.Latitude, coordinate.Longitude)];
        }

        private static Dictionary<string, VroomMatrix> MapToVroomMatrices(FleetPlanRequest fleetPlanRequest)
        {
            if (fleetPlanRequest.RouteMatrices is null)
            {
                return null;
            }

            // VROOM needs a travel time for each pair. One that is longer than every working day keeps
            // vehicles from going where there is no way.
            long unreachableDuration = 1 + fleetPlanRequest.Vehicles.Max(vehicle =>
                MapToSeconds(vehicle.WorkingHours.End - vehicle.WorkingHours.Start));

            return fleetPlanRequest.RouteMatrices.Index().ToDictionary(
                routeMatrix => GetMatrixName(routeMatrix.Index),
                routeMatrix => MapToVroomMatrix(
                    routeMatrix.Item,
                    fleetPlanRequest.Locations.Count,
                    unreachableDuration));
        }

        private static VroomMatrix MapToVroomMatrix(
            RouteMatrix routeMatrix,
            int locationCount,
            long unreachableDuration)
        {
            List<List<long>> durations = Enumerable.Range(start: 0, locationCount)
                .Select(_ => Enumerable.Repeat(unreachableDuration, locationCount).ToList())
                    .ToList();

            foreach (RouteMatrixCell cell in routeMatrix.Cells.Where(cell => cell.Duration is not null))
            {
                durations[cell.OriginIndex][cell.DestinationIndex] = MapToSeconds(cell.Duration.Value);
            }

            return new VroomMatrix { Durations = durations };
        }

        private static string GetMatrixName(int index) =>
            $"matrix-{index}";

        private static List<string> GetSkills(FleetPlanRequest fleetPlanRequest)
        {
            return fleetPlanRequest.Vehicles.SelectMany(vehicle => vehicle.Skills ?? [])
                .Concat(fleetPlanRequest.Jobs.SelectMany(job => job.Skills ?? []))
                    .Distinct()
                        .ToList();
        }

        private static bool IsShipment(FleetJob fleetJob) =>
            fleetJob.Pickup is not null && fleetJob.Delivery is not null;

        private static VroomVehicle MapToVroomVehicle(
            FleetVehicle fleetVehicle,
            int index,
            List<string> skills,
            Dictionary<(double, double), int> locationIndexes)
        {
            return new VroomVehicle
            {
                Id = index,
                Profile = MapToVroomProfile(fleetVehicle),
                Start = MapToPosition(fleetVehicle.Start),
                StartIndex = MapToLocationIndex(fleetVehicle.Start, locationIndexes),
                End = MapToPosition(fleetVehicle.End),
                EndIndex = MapToLocationIndex(fleetVehicle.End, locationIndexes),
                Capacity = fleetVehicle.Capacities,
                Skills = MapToSkillNumbers(fleetVehicle.Skills, skills),
                TimeWindow = MapToSeconds(fleetVehicle.WorkingHours),
                Breaks = fleetVehicle.Breaks?.Select(MapToVroomBreak).ToList(),
                MaxTasks = fleetVehicle.MaximumStopCount
            };
        }

        private static VroomProfile MapToVroomProfile(FleetVehicle fleetVehicle)
        {
            return new VroomProfile
            {
                RouteProfile = fleetVehicle.Profile,

                MatrixName = fleetVehicle.RouteMatrixIndex is int routeMatrixIndex
                    ? GetMatrixName(routeMatrixIndex)
                    : null
            };
        }

        private static VroomBreak MapToVroomBreak(FleetBreak fleetBreak, int index)
        {
            return new VroomBreak
            {
                Id = index,
                Service = MapToSeconds(fleetBreak.Duration),
                TimeWindows = MapToTimeWindows(fleetBreak.TimeWindows)
            };
        }

        private static VroomJob MapToVroomJob(
            FleetJob fleetJob,
            int index,
            List<string> skills,
            Dictionary<(double, double), int> locationIndexes)
        {
            FleetStop fleetStop = fleetJob.Delivery ?? fleetJob.Pickup;

            return new VroomJob
            {
                Id = index,
                Location = MapToPosition(fleetStop.Location),
                LocationIndex = MapToLocationIndex(fleetStop.Location, locationIndexes),
                Service = MapToSeconds(fleetStop.ServiceDuration),
                Delivery = fleetJob.Delivery is null ? null : fleetJob.Amounts,
                Pickup = fleetJob.Pickup is null ? null : fleetJob.Amounts,
                Skills = MapToSkillNumbers(fleetJob.Skills, skills),
                Priority = fleetJob.Priority,
                TimeWindows = MapToTimeWindows(fleetStop.TimeWindows)
            };
        }

        private static VroomShipment MapToVroomShipment(
            FleetJob fleetJob,
            int index,
            List<string> skills,
            Dictionary<(double, double), int> locationIndexes)
        {
            return new VroomShipment
            {
                Amount = fleetJob.Amounts,
                Skills = MapToSkillNumbers(fleetJob.Skills, skills),
                Priority = fleetJob.Priority,
                Pickup = MapToVroomShipmentStop(fleetJob.Pickup, index, locationIndexes),
                Delivery = MapToVroomShipmentStop(fleetJob.Delivery, index, locationIndexes)
            };
        }

        private static VroomShipmentStop MapToVroomShipmentStop(
            FleetStop fleetStop,
            int index,
            Dictionary<(double, double), int> locationIndexes)
        {
            return new VroomShipmentStop
            {
                Id = index,
                Location = MapToPosition(fleetStop.Location),
                LocationIndex = MapToLocationIndex(fleetStop.Location, locationIndexes),
                Service = MapToSeconds(fleetStop.ServiceDuration),
                TimeWindows = MapToTimeWindows(fleetStop.TimeWindows)
            };
        }

        private static double[] MapToPosition(Coordinate coordinate) =>
            coordinate is null ? null : [coordinate.Longitude, coordinate.Latitude];

        private static List<int> MapToSkillNumbers(List<string> names, List<string> skills) =>
            names?.Select(name => skills.IndexOf(name)).ToList();

        // An empty list would mean that there is no good time at all.
        private static List<long[]> MapToTimeWindows(List<TimeWindow> timeWindows)
        {
            return timeWindows is { Count: > 0 }
                ? timeWindows.Select(MapToSeconds).ToList()
                : null;
        }

        private static long[] MapToSeconds(TimeWindow timeWindow) =>
            [timeWindow.Start.ToUnixTimeSeconds(), timeWindow.End.ToUnixTimeSeconds()];

        private static int MapToSeconds(TimeSpan duration) =>
            (int)Math.Ceiling(duration.TotalSeconds);

        // VROOM lists both ends of a job that it can't fit in, so its number can come twice.
        private static FleetPlan MapToFleetPlan(
            VroomPlanResponse vroomPlanResponse,
            FleetPlanRequest fleetPlanRequest)
        {
            return new FleetPlan
            {
                Routes = vroomPlanResponse.Routes
                    .Select(vroomRoute => MapToFleetRoute(vroomRoute, fleetPlanRequest))
                        .ToList(),

                UnassignedJobIds = vroomPlanResponse.Unassigned
                    .Select(vroomUnassignedJob => vroomUnassignedJob.Id)
                        .Distinct()
                            .Order()
                                .Select(index => fleetPlanRequest.Jobs[index].Id)
                                    .ToList()
            };
        }

        private static FleetRoute MapToFleetRoute(VroomRoute vroomRoute, FleetPlanRequest fleetPlanRequest)
        {
            FleetVehicle fleetVehicle = fleetPlanRequest.Vehicles[vroomRoute.Vehicle];
            TimeSpan offset = fleetVehicle.WorkingHours.Start.Offset;

            return new FleetRoute
            {
                VehicleId = fleetVehicle.Id,

                Stops = vroomRoute.Steps
                    .Select(vroomStep => MapToFleetRouteStop(vroomStep, fleetPlanRequest.Jobs, offset))
                        .ToList(),

                Path = MapToPath(vroomRoute.Geometry),
                DistanceInMeters = vroomRoute.Distance,
                Duration = TimeSpan.FromSeconds(vroomRoute.Duration),
                WaitingDuration = TimeSpan.FromSeconds(vroomRoute.WaitingTime)
            };
        }

        // The times are in the time zone of the vehicle's working hours.
        private static FleetRouteStop MapToFleetRouteStop(
            VroomStep vroomStep,
            List<FleetJob> fleetJobs,
            TimeSpan offset)
        {
            FleetJob fleetJob = vroomStep.Id is int index && vroomStep.Type is not BreakStepType
                ? fleetJobs[index]
                : null;

            return new FleetRouteStop
            {
                Type = MapToFleetRouteStopType(vroomStep.Type, fleetJob),
                JobId = fleetJob?.Id,
                Location = MapToCoordinate(vroomStep.Location),
                ArrivesAt = DateTimeOffset.FromUnixTimeSeconds(vroomStep.Arrival).ToOffset(offset),
                WaitingDuration = TimeSpan.FromSeconds(vroomStep.WaitingTime),
                ServiceDuration = TimeSpan.FromSeconds(vroomStep.Service)
            };
        }

        // VROOM doesn't say where a break is.
        private static Coordinate MapToCoordinate(double[] position) =>
            position is null ? null : new Coordinate { Latitude = position[1], Longitude = position[0] };

        // VROOM calls a stop "job" if it's the only one of its job.
        private static FleetRouteStopType MapToFleetRouteStopType(string stepType, FleetJob fleetJob)
        {
            return stepType switch
            {
                StartStepType => FleetRouteStopType.Start,
                EndStepType => FleetRouteStopType.End,
                BreakStepType => FleetRouteStopType.Break,
                PickupStepType => FleetRouteStopType.Pickup,
                _ => fleetJob.Delivery is null ? FleetRouteStopType.Pickup : FleetRouteStopType.Delivery
            };
        }

        // The line comes as text in Google's polyline format, which holds the difference between each
        // latitude and longitude and the one before.
        private static LineString MapToPath(string geometry)
        {
            if (string.IsNullOrEmpty(geometry))
            {
                return null;
            }

            var coordinates = new List<Coordinate>();
            int position = 0;
            int latitude = 0;
            int longitude = 0;

            while (position < geometry.Length)
            {
                latitude += ReadDifference(geometry, ref position);
                longitude += ReadDifference(geometry, ref position);

                coordinates.Add(new Coordinate
                {
                    Latitude = latitude / PolylineFactor,
                    Longitude = longitude / PolylineFactor
                });
            }

            return new LineString { Coordinates = coordinates };
        }

        private static int ReadDifference(string geometry, ref int position)
        {
            int value = 0;
            int shift = 0;
            int chunk;

            do
            {
                chunk = geometry[position++] - 63;
                value |= (chunk & 0x1F) << shift;
                shift += 5;
            }
            while (chunk >= 0x20);

            return (value & 1) is 0 ? value >> 1 : ~(value >> 1);
        }
    }
}

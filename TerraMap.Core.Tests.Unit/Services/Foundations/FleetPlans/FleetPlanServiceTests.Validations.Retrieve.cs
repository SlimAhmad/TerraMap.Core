// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.FleetPlans
{
    public partial class FleetPlanServiceTests
    {
        public static TheoryData<Action<FleetPlanRequest>, string, string> InvalidFleetPlanRequests()
        {
            const string idMessage = "A name that no other one has is required";
            const string coordinateMessage = "Latitude must be between -90 and 90, and longitude between -180 and 180";
            const string hoursMessage = "An end that is after the start is required";
            const string skillMessage = "Names are required";
            const string priorityMessage = "Value must be between 0 and 100";

            const string loadMessage =
                "Values of 0 or more are required, for the same measures in all vehicles and jobs";

            const string stopMessage =
                "A location in the world, a service duration of 0 or more " +
                    "and time windows that end after they start are required";

            const string breakMessage =
                "A duration of more than 0 that fits in the working hours is required, and time windows " +
                    "that end after they start, with at least one in the working hours";

            const string matrixMessage = "Value must be the position of a route matrix";
            DateTimeOffset someDate = DateTimeOffset.UnixEpoch;
            var emptyTimeWindow = new TimeWindow { Start = someDate, End = someDate };

            var beforeWorkTimeWindow =
                new TimeWindow { Start = someDate.AddDays(-2), End = someDate.AddDays(-1) };

            var afterWorkTimeWindow =
                new TimeWindow { Start = someDate.AddDays(2), End = someDate.AddDays(3) };

            return new TheoryData<Action<FleetPlanRequest>, string, string>
            {
                { request => request.Vehicles = null, "Vehicles", "At least 1 vehicle is required" },
                { request => request.Vehicles = [], "Vehicles", "At least 1 vehicle is required" },
                { request => request.Vehicles = [null], "Vehicles", "At least 1 vehicle is required" },
                { request => request.Jobs = null, "Jobs", "At least 1 job is required" },
                { request => request.Jobs = [], "Jobs", "At least 1 job is required" },
                { request => request.Jobs = [null], "Jobs", "At least 1 job is required" },
                { request => request.Vehicles[0].Id = null, "Vehicles[0].Id", idMessage },
                { request => request.Vehicles[0].Id = " ", "Vehicles[0].Id", idMessage },
                {
                    request => request.Vehicles[0].Start = request.Vehicles[0].End = null,
                    "Vehicles[0]",
                    "A start or an end is required"
                },
                { request => request.Vehicles[0].Start.Latitude = 90.1, "Vehicles[0].Start", coordinateMessage },
                { request => request.Vehicles[0].End.Longitude = double.NaN, "Vehicles[0].End", coordinateMessage },
                {
                    request => request.Vehicles[0].Profile = (RouteProfile)99,
                    "Vehicles[0].Profile",
                    "Value is not recognized"
                },
                { request => request.Vehicles[0].WorkingHours = null, "Vehicles[0].WorkingHours", hoursMessage },
                {
                    request => request.Vehicles[0].WorkingHours = emptyTimeWindow,
                    "Vehicles[0].WorkingHours",
                    hoursMessage
                },
                { request => request.Vehicles[0].Breaks = [null], "Vehicles[0].Breaks", breakMessage },
                {
                    request => request.Vehicles[0].Breaks = [new FleetBreak()],
                    "Vehicles[0].Breaks",
                    breakMessage
                },
                {
                    request => request.Vehicles[0].Breaks = [CreateFleetBreak(hours: 100)],
                    "Vehicles[0].Breaks",
                    breakMessage
                },
                {
                    request => request.Vehicles[0].Breaks = [CreateFleetBreak(hours: 1, emptyTimeWindow)],
                    "Vehicles[0].Breaks",
                    breakMessage
                },
                {
                    request => request.Vehicles[0].Breaks = [CreateFleetBreak(hours: 1, beforeWorkTimeWindow)],
                    "Vehicles[0].Breaks",
                    breakMessage
                },
                {
                    request => request.Vehicles[0].Breaks = [CreateFleetBreak(hours: 1, afterWorkTimeWindow)],
                    "Vehicles[0].Breaks",
                    breakMessage
                },
                { request => request.Vehicles[0].RouteMatrixIndex = 0, "Vehicles[0].RouteMatrixIndex", matrixMessage },
                { request => request.Vehicles[0].RouteMatrixIndex = -1, "Vehicles[0].RouteMatrixIndex", matrixMessage },
                { request => request.Vehicles[0].Capacities = null, "Vehicles[0].Capacities", loadMessage },
                { request => request.Vehicles[0].Capacities[1] = -1, "Vehicles[0].Capacities", loadMessage },
                { request => request.Vehicles[0].Skills = [""], "Vehicles[0].Skills", skillMessage },
                {
                    request => request.Vehicles[0].MaximumStopCount = 0,
                    "Vehicles[0].MaximumStopCount",
                    "Value must be 1 or more"
                },
                { request => request.Jobs[1].Id = null, "Jobs[1].Id", idMessage },
                {
                    request => request.Jobs[1].Pickup = request.Jobs[1].Delivery = null,
                    "Jobs[1]",
                    "A pickup or a delivery is required"
                },
                { request => request.Jobs[1].Pickup.Location = null, "Jobs[1].Pickup", stopMessage },
                { request => request.Jobs[1].Delivery.Location.Latitude = -90.1, "Jobs[1].Delivery", stopMessage },
                {
                    request => request.Jobs[1].Delivery.ServiceDuration = TimeSpan.FromSeconds(-1),
                    "Jobs[1].Delivery",
                    stopMessage
                },
                { request => request.Jobs[1].Pickup.TimeWindows = [null], "Jobs[1].Pickup", stopMessage },
                {
                    request => request.Jobs[1].Pickup.TimeWindows = [emptyTimeWindow],
                    "Jobs[1].Pickup",
                    stopMessage
                },
                { request => request.Jobs[1].Amounts = [1], "Jobs[1].Amounts", loadMessage },
                { request => request.Jobs[1].Amounts = [-1, 0], "Jobs[1].Amounts", loadMessage },
                { request => request.Jobs[1].Skills = [null], "Jobs[1].Skills", skillMessage },
                { request => request.Jobs[1].Priority = -1, "Jobs[1].Priority", priorityMessage },
                { request => request.Jobs[1].Priority = 101, "Jobs[1].Priority", priorityMessage }
            };
        }

        public static TheoryData<FleetPlanRequest, FleetPlanCapabilities, string>
            UnsupportedFleetPlanRequests()
        {
            FleetPlanRequest fleetPlanRequest = CreateRandomFleetPlanRequest();
            FleetPlanRequest truckFleetPlanRequest = CreateRandomFleetPlanRequest();
            truckFleetPlanRequest.Vehicles[0].Profile = RouteProfile.Trucking;
            FleetPlanRequest bigFleetPlanRequest = CreateRandomFleetPlanRequest();
            bigFleetPlanRequest.Vehicles.Add(CreateRandomFleetVehicle());
            FleetPlanCapabilities smallCapabilities = CreateFleetPlanCapabilities();
            smallCapabilities.MaximumJobCount = 1;
            FleetPlanRequest breakFleetPlanRequest = CreateRandomFleetPlanRequest();
            breakFleetPlanRequest.Vehicles[0].Breaks = [CreateFleetBreak(hours: 1)];
            FleetPlanRequest matrixFleetPlanRequest = CreateRandomFleetPlanRequest();
            matrixFleetPlanRequest.Vehicles[0].RouteMatrixIndex = 0;
            matrixFleetPlanRequest.RouteMatrices = [new RouteMatrix()];

            return new TheoryData<FleetPlanRequest, FleetPlanCapabilities, string>
            {
                {
                    fleetPlanRequest,
                    null,
                    "Fleet plans are not supported, no fleet plan provider is registered."
                },
                {
                    truckFleetPlanRequest,
                    CreateFleetPlanCapabilities(),
                    "Route profile Trucking is not supported by the provider."
                },
                {
                    fleetPlanRequest,
                    smallCapabilities,
                    "2 jobs are not supported, the provider supports up to 1."
                },
                {
                    bigFleetPlanRequest,
                    CreateFleetPlanCapabilities(),
                    "2 vehicles are not supported, the provider supports up to 1."
                },
                {
                    breakFleetPlanRequest,
                    CreateFleetPlanCapabilities(),
                    "Breaks are not supported by the provider."
                },
                {
                    matrixFleetPlanRequest,
                    CreateFleetPlanCapabilities(),
                    "Vehicle limits are not supported by the provider, because it can't use route matrices."
                }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfFleetPlanRequestIsNullAndLogItAsync()
        {
            // given
            FleetPlanRequest nullFleetPlanRequest = null;

            var nullFleetPlanRequestException =
                new NullFleetPlanRequestException(
                    message: "Fleet plan request is null.");

            var expectedFleetPlanValidationException =
                new FleetPlanValidationException(
                    message: "Fleet plan validation error occurred, fix the errors and try again.",
                    innerException: nullFleetPlanRequestException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanService.RetrieveFleetPlanAsync(
                    nullFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanValidationException actualFleetPlanValidationException =
                await Assert.ThrowsAsync<FleetPlanValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanValidationException.Should().BeEquivalentTo(
                expectedFleetPlanValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidFleetPlanRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfFleetPlanRequestIsInvalidAndLogItAsync(
            Action<FleetPlanRequest> invalidateFleetPlanRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            FleetPlanRequest invalidFleetPlanRequest = CreateRandomFleetPlanRequest();
            invalidateFleetPlanRequest(invalidFleetPlanRequest);

            var invalidFleetPlanRequestException =
                new InvalidFleetPlanRequestException(
                    message: "Fleet plan request is invalid, fix the errors and try again.");

            invalidFleetPlanRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedFleetPlanValidationException =
                new FleetPlanValidationException(
                    message: "Fleet plan validation error occurred, fix the errors and try again.",
                    innerException: invalidFleetPlanRequestException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanService.RetrieveFleetPlanAsync(
                    invalidFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanValidationException actualFleetPlanValidationException =
                await Assert.ThrowsAsync<FleetPlanValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanValidationException.Should().BeEquivalentTo(
                expectedFleetPlanValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(UnsupportedFleetPlanRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfFleetPlanRequestIsNotSupportedAndLogItAsync(
            FleetPlanRequest unsupportedFleetPlanRequest,
            FleetPlanCapabilities fleetPlanCapabilities,
            string expectedMessage)
        {
            // given
            var notSupportedFleetPlanException =
                new NotSupportedFleetPlanException(
                    message: expectedMessage);

            var expectedFleetPlanValidationException =
                new FleetPlanValidationException(
                    message: "Fleet plan validation error occurred, fix the errors and try again.",
                    innerException: notSupportedFleetPlanException);

            SetupCapabilities(fleetPlanCapabilities);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanService.RetrieveFleetPlanAsync(
                    unsupportedFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanValidationException actualFleetPlanValidationException =
                await Assert.ThrowsAsync<FleetPlanValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanValidationException.Should().BeEquivalentTo(
                expectedFleetPlanValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}

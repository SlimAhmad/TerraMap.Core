// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Vroom.Brokers.Loggings;
using TerraMap.Providers.Vroom.Brokers.Vrooms;
using TerraMap.Providers.Vroom.Models.Brokers.Vrooms;
using TerraMap.Providers.Vroom.Services.Foundations.VroomFleetPlans;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Vroom.Tests.Unit.Services.Foundations.VroomFleetPlans
{
    public partial class VroomFleetPlanServiceTests
    {
        private readonly Mock<IVroomBroker> vroomBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IVroomFleetPlanService vroomFleetPlanService;

        public VroomFleetPlanServiceTests()
        {
            this.vroomBrokerMock = new Mock<IVroomBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.vroomFleetPlanService = new VroomFleetPlanService(
                vroomBroker: this.vroomBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> CriticalDependencyExceptions()
        {
            return new TheoryData<Exception>
            {
                CreateHttpRequestException(statusCode: null),
                CreateHttpRequestException(HttpStatusCode.Unauthorized),
                CreateHttpRequestException(HttpStatusCode.Forbidden),
                CreateHttpRequestException(HttpStatusCode.NotFound)
            };
        }

        public static TheoryData<Exception> DependencyExceptions()
        {
            return new TheoryData<Exception>
            {
                CreateHttpRequestException(HttpStatusCode.TooManyRequests),
                CreateHttpRequestException(HttpStatusCode.InternalServerError),
                CreateHttpRequestException(HttpStatusCode.ServiceUnavailable),
                new JsonException(GetRandomString())
            };
        }

        private static HttpRequestException CreateHttpRequestException(HttpStatusCode? statusCode) =>
            new HttpRequestException(GetRandomString(), inner: null, statusCode);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<VroomPlanRequest, bool>> SameVroomPlanRequestAs(
            VroomPlanRequest expectedVroomPlanRequest)
        {
            return actualVroomPlanRequest =>
                IsSame(actualVroomPlanRequest, expectedVroomPlanRequest);
        }

        private static bool IsSame(VroomPlanRequest actual, VroomPlanRequest expected) =>
            JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private static FleetPlanRequest CreateFleetPlanRequest()
        {
            return new FleetPlanRequest
            {
                Vehicles =
                [
                    new FleetVehicle
                    {
                        Id = "van",
                        End = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                        Profile = RouteProfile.Driving,
                        WorkingHours = CreateTimeWindow(startHour: 8, endHour: 16)
                    }
                ],

                Jobs =
                [
                    new FleetJob
                    {
                        Id = "parcel",
                        Delivery = CreateFleetStop(latitude: 6.6, longitude: 3.5)
                    }
                ]
            };
        }

        private static FleetStop CreateFleetStop(double latitude, double longitude) =>
            new FleetStop { Location = new Coordinate { Latitude = latitude, Longitude = longitude } };

        private static TimeWindow CreateTimeWindow(int startHour, int endHour)
        {
            return new TimeWindow
            {
                Start = CreateDate(startHour),
                End = CreateDate(endHour)
            };
        }

        // 1970 keeps the seconds small, and the offset must come back in the plan.
        private static DateTimeOffset CreateDate(int hour, int second = 0)
        {
            return new DateTimeOffset(
                year: 1970,
                month: 1,
                day: 2,
                hour,
                minute: 0,
                second,
                offset: TimeSpan.FromHours(1));
        }

        private void VerifyNoOtherCalls()
        {
            this.vroomBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}

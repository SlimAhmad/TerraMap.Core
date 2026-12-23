// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.FleetPlans;
using TerraMap.Core.Models.Services.Orchestrations.FleetPlans.Exceptions;
using TerraMap.Core.Services.Orchestrations.FleetPlans;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.FleetPlans
{
    public partial class FleetPlanClientTests
    {
        private readonly Mock<IFleetPlanOrchestrationService> fleetPlanOrchestrationServiceMock;
        private readonly IFleetPlanClient fleetPlanClient;

        public FleetPlanClientTests()
        {
            this.fleetPlanOrchestrationServiceMock = new Mock<IFleetPlanOrchestrationService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.fleetPlanOrchestrationServiceMock.Object)
                    .BuildServiceProvider();

            this.fleetPlanClient = new FleetPlanClient(serviceProvider);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new FleetPlanOrchestrationDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new FleetPlanOrchestrationDependencyException(GetRandomString(), innerException),
                new FleetPlanOrchestrationServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.FleetPlans;
using TerraMap.Core.Services.Foundations.FleetPlans;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.FleetPlans
{
    public partial class FleetPlanClientTests
    {
        private readonly Mock<IFleetPlanService> fleetPlanServiceMock;
        private readonly IFleetPlanClient fleetPlanClient;

        public FleetPlanClientTests()
        {
            this.fleetPlanServiceMock = new Mock<IFleetPlanService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.fleetPlanServiceMock.Object)
                    .BuildServiceProvider();

            this.fleetPlanClient = new FleetPlanClient(serviceProvider);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

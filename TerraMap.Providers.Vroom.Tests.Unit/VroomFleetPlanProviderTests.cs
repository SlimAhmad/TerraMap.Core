// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Vroom.Models.Configurations;
using TerraMap.Providers.Vroom.Services.Foundations.VroomFleetPlans;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Vroom.Tests.Unit
{
    public class VroomFleetPlanProviderTests
    {
        private readonly Mock<IVroomFleetPlanService> vroomFleetPlanServiceMock;
        private readonly VroomFleetPlanProvider vroomFleetPlanProvider;

        public VroomFleetPlanProviderTests()
        {
            this.vroomFleetPlanServiceMock = new Mock<IVroomFleetPlanService>();

            this.vroomFleetPlanProvider =
                new VroomFleetPlanProvider(this.vroomFleetPlanServiceMock.Object);
        }

        [Fact]
        public async Task ShouldGetFleetPlanAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            FleetPlanRequest inputFleetPlanRequest = CreateRandom<FleetPlanRequest>();
            FleetPlan returnedValue = CreateRandom<FleetPlan>();
            FleetPlan expectedValue = returnedValue.DeepClone();

            this.vroomFleetPlanServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(inputFleetPlanRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            FleetPlan actualValue =
                await this.vroomFleetPlanProvider.GetFleetPlanAsync(
                    inputFleetPlanRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.vroomFleetPlanServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(inputFleetPlanRequest, cancellationToken),
                    Times.Once);

            this.vroomFleetPlanServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void ShouldDescribeWhatTheServerSupports()
        {
            // given
            var vroomConfiguration = new VroomConfiguration();
            vroomConfiguration.ServerUrl = "http://localhost:3000";

            var expectedFleetPlanCapabilities = new FleetPlanCapabilities
            {
                Profiles = [RouteProfile.Driving],
                MaximumVehicleCount = 200,
                MaximumJobCount = 1000,
                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var vroomFleetPlanProvider = new VroomFleetPlanProvider(vroomConfiguration);

            // then
            vroomFleetPlanProvider.Name.Should().Be("VROOM");
            vroomFleetPlanProvider.Capabilities.Should().BeEquivalentTo(expectedFleetPlanCapabilities);
        }

        [Fact]
        public void ShouldThrowArgumentExceptionOnCreateIfServerIsMissing()
        {
            // given
            var vroomConfiguration = new VroomConfiguration();

            // when
            Action createAction = () => new VroomFleetPlanProvider(vroomConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static T CreateRandom<T>() where T : class
        {
            var filler = new Filler<T>();
            filler.Setup().OnType<DateTimeOffset>().Use(DateTimeOffset.UtcNow);

            return filler.Create();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

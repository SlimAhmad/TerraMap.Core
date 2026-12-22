// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using FluentAssertions;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Coordinations;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Foundations;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Helpers;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Managements;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Orchestrations;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Processings;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.UberManagements;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Views;

namespace TerraMap.Core.Tests.Unit.Architectures
{
    public partial class ServiceDependencyTests
    {
        [Theory]
        [InlineData(typeof(RouteService))]
        [InlineData(typeof(SupportedRouteService))]
        [InlineData(typeof(RouteProcessingService))]
        [InlineData(typeof(TwoFoundationOrchestrationService))]
        [InlineData(typeof(ThreeFoundationOrchestrationService))]
        [InlineData(typeof(TwoProcessingOrchestrationService))]
        [InlineData(typeof(RouteCoordinationService))]
        [InlineData(typeof(RouteManagementService))]
        [InlineData(typeof(RouteUberManagementService))]
        [InlineData(typeof(RouteViewService))]
        public void ShouldAcceptServiceIfDependenciesFollowHierarchy(Type serviceType)
        {
            // given . when
            IEnumerable<string> actualViolations = GetDependencyViolations(serviceType);

            // then
            actualViolations.Should().BeEmpty();
        }

        [Theory]
        [InlineData(typeof(BrokerlessRouteService))]
        [InlineData(typeof(TwoBrokerRouteService))]
        [InlineData(typeof(SameLayerRouteService))]
        [InlineData(typeof(BrokerRouteProcessingService))]
        [InlineData(typeof(TwoFoundationRouteProcessingService))]
        [InlineData(typeof(OneFoundationOrchestrationService))]
        [InlineData(typeof(FourFoundationOrchestrationService))]
        [InlineData(typeof(MixedOrchestrationService))]
        [InlineData(typeof(ProcessingCoordinationService))]
        [InlineData(typeof(OrchestrationManagementService))]
        [InlineData(typeof(CoordinationUberManagementService))]
        [InlineData(typeof(RouteHelperService))]
        [InlineData(typeof(TwoClientRouteViewService))]
        [InlineData(typeof(FoundationRouteViewService))]
        public void ShouldRejectServiceIfDependenciesBreakHierarchy(Type serviceType)
        {
            // given . when
            IEnumerable<string> actualViolations = GetDependencyViolations(serviceType);

            // then
            actualViolations.Should().NotBeEmpty();
        }
    }
}

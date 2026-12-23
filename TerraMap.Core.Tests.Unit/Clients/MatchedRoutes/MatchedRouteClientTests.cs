// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.MatchedRoutes;
using TerraMap.Core.Services.Foundations.MatchedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.MatchedRoutes
{
    public partial class MatchedRouteClientTests
    {
        private readonly Mock<IMatchedRouteService> matchedRouteServiceMock;
        private readonly IMatchedRouteClient matchedRouteClient;

        public MatchedRouteClientTests()
        {
            this.matchedRouteServiceMock = new Mock<IMatchedRouteService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.matchedRouteServiceMock.Object)
                    .BuildServiceProvider();

            this.matchedRouteClient = new MatchedRouteClient(serviceProvider);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

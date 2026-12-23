// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.MatchedRoutes;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;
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

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new MatchedRouteValidationException(GetRandomString(), innerException),
                new MatchedRouteDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new MatchedRouteDependencyException(GetRandomString(), innerException),
                new MatchedRouteServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

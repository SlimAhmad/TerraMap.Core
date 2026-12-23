// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.Routes;
using TerraMap.Core.Models.Services.Processings.Routes.Exceptions;
using TerraMap.Core.Services.Processings.Routes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Routes
{
    public partial class RouteClientTests
    {
        private readonly Mock<IRouteProcessingService> routeProcessingServiceMock;
        private readonly IRouteClient routeClient;

        public RouteClientTests()
        {
            this.routeProcessingServiceMock = new Mock<IRouteProcessingService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.routeProcessingServiceMock.Object)
                    .BuildServiceProvider();

            this.routeClient = new RouteClient(serviceProvider);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new RouteProcessingDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new RouteProcessingDependencyException(GetRandomString(), innerException),
                new RouteProcessingServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

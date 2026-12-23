// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.RouteMatrices;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;
using TerraMap.Core.Services.Foundations.RouteMatrices;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.RouteMatrices
{
    public partial class RouteMatrixClientTests
    {
        private readonly Mock<IRouteMatrixService> routeMatrixServiceMock;
        private readonly IRouteMatrixClient routeMatrixClient;

        public RouteMatrixClientTests()
        {
            this.routeMatrixServiceMock = new Mock<IRouteMatrixService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.routeMatrixServiceMock.Object)
                    .BuildServiceProvider();

            this.routeMatrixClient = new RouteMatrixClient(serviceProvider);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new RouteMatrixValidationException(GetRandomString(), innerException),
                new RouteMatrixDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new RouteMatrixDependencyException(GetRandomString(), innerException),
                new RouteMatrixServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

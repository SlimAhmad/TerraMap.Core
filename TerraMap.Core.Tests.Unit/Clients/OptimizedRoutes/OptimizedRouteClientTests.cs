// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.OptimizedRoutes;
using TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions;
using TerraMap.Core.Services.Foundations.OptimizedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.OptimizedRoutes
{
    public partial class OptimizedRouteClientTests
    {
        private readonly Mock<IOptimizedRouteService> optimizedRouteServiceMock;
        private readonly IOptimizedRouteClient optimizedRouteClient;

        public OptimizedRouteClientTests()
        {
            this.optimizedRouteServiceMock = new Mock<IOptimizedRouteService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.optimizedRouteServiceMock.Object)
                    .BuildServiceProvider();

            this.optimizedRouteClient = new OptimizedRouteClient(serviceProvider);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new OptimizedRouteValidationException(GetRandomString(), innerException),
                new OptimizedRouteDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new OptimizedRouteDependencyException(GetRandomString(), innerException),
                new OptimizedRouteServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}

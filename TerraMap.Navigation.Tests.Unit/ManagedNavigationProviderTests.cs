// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.NavigationSessions.Exceptions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Configurations;
using TerraMap.Navigation.Models.Services.Coordinations.Trips.Exceptions;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Services.Coordinations.Trips;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit
{
    public class ManagedNavigationProviderTests
    {
        private readonly Mock<ITripCoordinationService> tripCoordinationServiceMock;
        private readonly ManagedNavigationProvider managedNavigationProvider;

        public ManagedNavigationProviderTests()
        {
            this.tripCoordinationServiceMock = new Mock<ITripCoordinationService>();

            this.managedNavigationProvider = new ManagedNavigationProvider(
                CreateNavigationConfiguration(),
                this.tripCoordinationServiceMock.Object);
        }

        [Fact]
        public async Task ShouldStartNavigationSessionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip returnedTrip = CreateRandomTrip();
            NavigationRequest inputNavigationRequest = CreateRandomTrip().Request;
            Trip actualTrip = null;

            var expectedTripSettings = new TripSettings
            {
                MaximumRouteDistanceInMeters = 50,
                OffRouteLocationCount = 3,
                ArrivalDistanceInMeters = 25,
                InstructionDistancesInMeters = [500, 50]
            };

            var expectedNavigationSession = new NavigationSession
            {
                Id = returnedTrip.Id,
                Request = returnedTrip.Request,
                Route = returnedTrip.Route,
                StartedDate = returnedTrip.StartedDate
            };

            this.tripCoordinationServiceMock.Setup(service =>
                service.StartTripAsync(It.IsAny<Trip>(), cancellationToken))
                    .Callback((Trip trip, CancellationToken _) => actualTrip = trip)
                        .ReturnsAsync(returnedTrip);

            // when
            NavigationSession actualNavigationSession =
                await this.managedNavigationProvider.StartNavigationSessionAsync(
                    inputNavigationRequest,
                    cancellationToken);

            // then
            actualNavigationSession.Should().BeEquivalentTo(expectedNavigationSession);
            actualTrip.Request.Should().BeSameAs(inputNavigationRequest);
            actualTrip.Settings.Should().BeEquivalentTo(expectedTripSettings);

            this.tripCoordinationServiceMock.Verify(service =>
                service.StartTripAsync(It.IsAny<Trip>(), cancellationToken),
                    Times.Once);

            this.tripCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldGetNavigationProgressAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip returnedTrip = CreateRandomTrip();

            var expectedNavigationProgress = new NavigationProgress
            {
                NavigationSessionId = returnedTrip.Id,
                Status = returnedTrip.Status,
                Route = returnedTrip.Route,
                Location = returnedTrip.Location,
                RouteCoordinate = returnedTrip.RouteCoordinate,
                CurrentStep = returnedTrip.CurrentStep,
                NextStep = returnedTrip.NextStep,
                DistanceToNextStepInMeters = returnedTrip.DistanceToNextStepInMeters,
                RemainingDistanceInMeters = returnedTrip.RemainingDistanceInMeters,
                RemainingDuration = returnedTrip.RemainingDuration
            };

            this.tripCoordinationServiceMock.Setup(service =>
                service.AdvanceTripByIdAsync(returnedTrip.Id, cancellationToken))
                    .ReturnsAsync(returnedTrip);

            // when
            NavigationProgress actualNavigationProgress =
                await this.managedNavigationProvider.GetNavigationProgressAsync(
                    returnedTrip.Id,
                    cancellationToken);

            // then
            actualNavigationProgress.Should().BeEquivalentTo(expectedNavigationProgress);

            this.tripCoordinationServiceMock.Verify(service =>
                service.AdvanceTripByIdAsync(returnedTrip.Id, cancellationToken),
                    Times.Once);

            this.tripCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldStopNavigationSessionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip returnedTrip = CreateRandomTrip();

            var expectedNavigationSession = new NavigationSession
            {
                Id = returnedTrip.Id,
                Request = returnedTrip.Request,
                Route = returnedTrip.Route,
                StartedDate = returnedTrip.StartedDate
            };

            this.tripCoordinationServiceMock.Setup(service =>
                service.StopTripByIdAsync(returnedTrip.Id, cancellationToken))
                    .ReturnsAsync(returnedTrip);

            // when
            NavigationSession actualNavigationSession =
                await this.managedNavigationProvider.StopNavigationSessionAsync(
                    returnedTrip.Id,
                    cancellationToken);

            // then
            actualNavigationSession.Should().BeEquivalentTo(expectedNavigationSession);

            this.tripCoordinationServiceMock.Verify(service =>
                service.StopTripByIdAsync(returnedTrip.Id, cancellationToken),
                    Times.Once);

            this.tripCoordinationServiceMock.VerifyNoOtherCalls();
        }

        public static TheoryData<Xeption, Type> TripCoordinationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new TripCoordinationDependencyValidationException(GetRandomString(), innerException),
                    typeof(INavigationProviderValidationException)
                },
                {
                    new TripCoordinationDependencyException(GetRandomString(), innerException),
                    typeof(INavigationProviderDependencyException)
                },
                {
                    new TripCoordinationServiceException(GetRandomString(), innerException),
                    typeof(INavigationProviderServiceException)
                }
            };
        }

        [Theory]
        [MemberData(nameof(TripCoordinationExceptions))]
        public async Task ShouldThrowProviderExceptionIfServiceFailsAsync(
            Xeption tripCoordinationException,
            Type expectedExceptionType)
        {
            // given
            this.tripCoordinationServiceMock.Setup(service =>
                service.AdvanceTripByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(tripCoordinationException);

            // when
            ValueTask<NavigationProgress> getNavigationProgressTask =
                this.managedNavigationProvider.GetNavigationProgressAsync(
                    navigationSessionId: Guid.NewGuid(),
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getNavigationProgressTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(tripCoordinationException.InnerException);
        }

        [Fact]
        public void ShouldDescribeWhatItsProvidersSupport()
        {
            // given . when
            var navigationProvider = new ManagedNavigationProvider(CreateNavigationConfiguration());

            // then
            navigationProvider.Name.Should().Be("TerraMap");
            navigationProvider.Capabilities.Profiles.Should().Equal(RouteProfile.Cycling);
            navigationProvider.Capabilities.IsVoiceSupported.Should().BeFalse();
            navigationProvider.Capabilities.Attribution.Should().Be("Some map");
        }

        [Fact]
        public void ShouldThrowArgumentNullExceptionOnCreateIfConfigurationIsNull()
        {
            // given
            NavigationConfiguration nullNavigationConfiguration = null;

            // when
            Action createAction = () => new ManagedNavigationProvider(nullNavigationConfiguration);

            // then
            createAction.Should().Throw<ArgumentNullException>();
        }

        public static TheoryData<Action<NavigationConfiguration>> InvalidChanges()
        {
            return new TheoryData<Action<NavigationConfiguration>>
            {
                configuration => configuration.RouteProvider = null,
                configuration => configuration.LocationProvider = null,
                configuration => configuration.MaximumRouteDistanceInMeters = double.NaN,
                configuration => configuration.OffRouteLocationCount = 0,
                configuration => configuration.ArrivalDistanceInMeters = 0,
                configuration => configuration.InstructionDistancesInMeters = null,
                configuration => configuration.InstructionDistancesInMeters = [],
                configuration => configuration.InstructionDistancesInMeters = [500, -1]
            };
        }

        [Theory]
        [MemberData(nameof(InvalidChanges))]
        public void ShouldThrowArgumentExceptionOnCreateIfConfigurationIsInvalid(
            Action<NavigationConfiguration> invalidChange)
        {
            // given
            NavigationConfiguration invalidNavigationConfiguration = CreateNavigationConfiguration();
            invalidChange(invalidNavigationConfiguration);

            // when
            Action createAction = () => new ManagedNavigationProvider(invalidNavigationConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static NavigationConfiguration CreateNavigationConfiguration()
        {
            var routeCapabilities = new RouteCapabilities
            {
                Profiles = [RouteProfile.Cycling],
                Attribution = "Some map"
            };

            var routeProviderMock = new Mock<IRouteProvider>();
            routeProviderMock.Setup(provider => provider.Capabilities).Returns(routeCapabilities);

            return new NavigationConfiguration
            {
                RouteProvider = routeProviderMock.Object,
                LocationProvider = new Mock<ILocationProvider>().Object
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Trip CreateRandomTrip()
        {
            var filler = new Filler<Trip>();
            filler.Setup().OnType<DateTimeOffset>().Use(DateTimeOffset.UtcNow);

            return filler.Create();
        }
    }
}

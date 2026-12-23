// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using Xunit;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Brokers.Mapboxes
{
    public class MapboxTripFeedTests
    {
        private readonly MapboxTripFeed mapboxTripFeed = new MapboxTripFeed();

        [Fact]
        public async Task ShouldReadNewestProgressWithUnreadVoiceAndRerouteAsync()
        {
            // given
            this.mapboxTripFeed.AddProgress(new MapboxTripProgress { IsRerouted = true, StepIndex = 1 });
            this.mapboxTripFeed.AddVoiceAnnouncement(voiceAnnouncement: "Turn left", voiceLanguage: "en");
            this.mapboxTripFeed.AddProgress(new MapboxTripProgress { StepIndex = 2 });

            var expectedProgress = new MapboxTripProgress
            {
                IsRerouted = true,
                StepIndex = 2,
                VoiceAnnouncement = "Turn left",
                VoiceLanguage = "en"
            };

            // when
            MapboxTripProgress actualProgress =
                await this.mapboxTripFeed.ReadProgressAsync(TestContext.Current.CancellationToken);

            // then
            actualProgress.Should().BeEquivalentTo(expectedProgress);
        }

        [Fact]
        public async Task ShouldWaitForNextProgressAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            this.mapboxTripFeed.AddProgress(new MapboxTripProgress { IsRerouted = true, StepIndex = 1 });
            await this.mapboxTripFeed.ReadProgressAsync(cancellationToken);
            Task<MapboxTripProgress> readTask = this.mapboxTripFeed.ReadProgressAsync(cancellationToken).AsTask();
            bool isReadBeforeProgress = readTask.IsCompleted;

            // when
            this.mapboxTripFeed.AddProgress(new MapboxTripProgress { StepIndex = 2 });
            MapboxTripProgress actualProgress = await readTask;

            // then
            isReadBeforeProgress.Should().BeFalse();
            actualProgress.Should().BeEquivalentTo(new MapboxTripProgress { StepIndex = 2 });
        }

        [Fact]
        public async Task ShouldRepeatProgressForLateVoiceAnnouncementAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            this.mapboxTripFeed.AddProgress(new MapboxTripProgress { StepIndex = 1 });
            await this.mapboxTripFeed.ReadProgressAsync(cancellationToken);

            var expectedProgress = new MapboxTripProgress
            {
                StepIndex = 1,
                VoiceAnnouncement = "Turn left",
                VoiceLanguage = "en"
            };

            // when
            this.mapboxTripFeed.AddVoiceAnnouncement(voiceAnnouncement: "Turn left", voiceLanguage: "en");
            MapboxTripProgress actualProgress = await this.mapboxTripFeed.ReadProgressAsync(cancellationToken);

            // then
            actualProgress.Should().BeEquivalentTo(expectedProgress);
        }

        [Fact]
        public async Task ShouldReadNoProgressIfTripEndsAsync()
        {
            // given
            Task<MapboxTripProgress> readTask =
                this.mapboxTripFeed.ReadProgressAsync(TestContext.Current.CancellationToken).AsTask();

            // when
            this.mapboxTripFeed.End();
            MapboxTripProgress noProgress = await readTask;

            // then
            noProgress.Should().BeNull();
        }

        [Fact]
        public async Task ShouldStopWaitingIfCancelledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();

            Task<MapboxTripProgress> readTask =
                this.mapboxTripFeed.ReadProgressAsync(cancellationTokenSource.Token).AsTask();

            // when
            await cancellationTokenSource.CancelAsync();
            Func<Task> readAction = () => readTask;

            // then
            await readAction.Should().ThrowAsync<OperationCanceledException>();
        }
    }
}

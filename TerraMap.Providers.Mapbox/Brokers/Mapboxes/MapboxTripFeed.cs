// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    // Mapbox's phone SDKs report progress and spoken instructions apart, and don't wait for a reader.
    // A slow reader gets the newest progress, with the instruction and the new route it hasn't seen.
    internal sealed class MapboxTripFeed
    {
        private readonly Lock feedLock = new Lock();
        private MapboxTripProgress newestProgress;
        private string unreadVoiceAnnouncement;
        private string unreadVoiceLanguage;
        private bool isRerouteUnread;
        private bool isProgressUnread;
        private bool isEnded;
        private TaskCompletionSource changed = CreateSignal();

        internal void AddProgress(MapboxTripProgress mapboxTripProgress)
        {
            lock (this.feedLock)
            {
                this.newestProgress = mapboxTripProgress;
                this.isProgressUnread = true;
                this.isRerouteUnread |= mapboxTripProgress.IsRerouted;
                SignalChange();
            }
        }

        internal void AddVoiceAnnouncement(string voiceAnnouncement, string voiceLanguage)
        {
            lock (this.feedLock)
            {
                this.unreadVoiceAnnouncement = voiceAnnouncement;
                this.unreadVoiceLanguage = voiceLanguage;
                this.isProgressUnread = this.newestProgress is not null;
                SignalChange();
            }
        }

        internal void End()
        {
            lock (this.feedLock)
            {
                this.isEnded = true;
                SignalChange();
            }
        }

        internal async ValueTask<MapboxTripProgress> ReadProgressAsync(
            CancellationToken cancellationToken = default)
        {
            while (true)
            {
                Task change;

                lock (this.feedLock)
                {
                    if (this.isEnded)
                    {
                        return null;
                    }

                    if (this.isProgressUnread)
                    {
                        return TakeProgress();
                    }

                    change = this.changed.Task;
                }

                await change.WaitAsync(cancellationToken);
            }
        }

        private MapboxTripProgress TakeProgress()
        {
            var mapboxTripProgress = new MapboxTripProgress
            {
                State = this.newestProgress.State,
                IsRerouted = this.isRerouteUnread,
                Route = this.newestProgress.Route,
                LegIndex = this.newestProgress.LegIndex,
                StepIndex = this.newestProgress.StepIndex,
                StepDistanceRemaining = this.newestProgress.StepDistanceRemaining,
                DistanceRemaining = this.newestProgress.DistanceRemaining,
                DurationRemaining = this.newestProgress.DurationRemaining,
                RawLocation = this.newestProgress.RawLocation,
                EnhancedLocation = this.newestProgress.EnhancedLocation,
                VoiceAnnouncement = this.unreadVoiceAnnouncement,
                VoiceLanguage = this.unreadVoiceLanguage
            };

            this.unreadVoiceAnnouncement = null;
            this.unreadVoiceLanguage = null;
            this.isRerouteUnread = false;
            this.isProgressUnread = false;

            return mapboxTripProgress;
        }

        private void SignalChange()
        {
            this.changed.TrySetResult();
            this.changed = CreateSignal();
        }

        private static TaskCompletionSource CreateSignal() =>
            new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}

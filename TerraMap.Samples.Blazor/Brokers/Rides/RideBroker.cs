// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Samples.Blazor.Models.Rides;
using TerraMap.Samples.Blazor.Models.Routes;

namespace TerraMap.Samples.Blazor.Brokers.Rides
{
    /// <summary>
    /// Stands in for the server of a real app. There, the phone of the driver sends its position to the
    /// server, and the server passes it on to the rider, for example with SignalR. Here a simulated
    /// driver drives the same ride for every visitor, again and again.
    /// </summary>
    public sealed class RideBroker : IAsyncDisposable
    {
        private const double MetersPerSecond = 40;
        private static readonly TimeSpan positionInterval = TimeSpan.FromMilliseconds(500);
        private static readonly TimeSpan arrivedDuration = TimeSpan.FromSeconds(8);
        private static readonly RoutePath pickupPath = new RoutePath(LagosRoutes.Pickup);
        private static readonly RoutePath tripPath = new RoutePath(LagosRoutes.Trip);
        private readonly CancellationTokenSource drivingCancellationTokenSource = new CancellationTokenSource();
        private readonly Task drivingTask;

        public RideBroker() =>
            this.drivingTask = DriveAsync(this.drivingCancellationTokenSource.Token);

        /// <summary>
        /// Occurs when the driver has sent a new position.
        /// </summary>
        public event EventHandler<RidePosition> PositionChanged;

        public async ValueTask DisposeAsync()
        {
            await this.drivingCancellationTokenSource.CancelAsync();
            await this.drivingTask;
        }

        private async Task DriveAsync(CancellationToken cancellationToken)
        {
            using var positionTimer = new PeriodicTimer(positionInterval);
            double drivenDistance = 0;

            try
            {
                while (await positionTimer.WaitForNextTickAsync(cancellationToken))
                {
                    RidePosition ridePosition = CreateRidePosition(drivenDistance);
                    PositionChanged?.Invoke(this, ridePosition);
                    drivenDistance += MetersPerSecond * positionInterval.TotalSeconds;

                    if (ridePosition.Stage is RideStage.Arrived)
                    {
                        await Task.Delay(arrivedDuration, cancellationToken);
                        drivenDistance = 0;
                    }
                }
            }
            catch (OperationCanceledException)
            { }
        }

        private static RidePosition CreateRidePosition(double drivenDistance)
        {
            if (drivenDistance < pickupPath.Length)
            {
                return new RidePosition
                {
                    Stage = RideStage.DriverOnTheWay,
                    Coordinate = pickupPath.GetCoordinate(drivenDistance)
                };
            }

            double tripDistance = drivenDistance - pickupPath.Length;

            return new RidePosition
            {
                Stage = tripDistance < tripPath.Length ? RideStage.OnTheTrip : RideStage.Arrived,
                Coordinate = tripPath.GetCoordinate(tripDistance)
            };
        }
    }
}

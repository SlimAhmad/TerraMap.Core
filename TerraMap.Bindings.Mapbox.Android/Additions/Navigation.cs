// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace Com.Mapbox.Navigation.Tripdata.Progress.Model
{
    using Com.Mapbox.Navigation.UI.Base.Formatter;

    partial class DistanceRemainingFormatter : IValueFormatter
    {
        Java.Lang.Object? IValueFormatter.Format(Java.Lang.Object? update) =>
            Format(((Java.Lang.Double)update!).DoubleValue());
    }

    partial class EstimatedTimeToArrivalFormatter : IValueFormatter
    {
        Java.Lang.Object? IValueFormatter.Format(Java.Lang.Object? update) =>
            Format(((Java.Lang.Long)update!).LongValue());
    }

    partial class PercentDistanceTraveledFormatter : IValueFormatter
    {
        Java.Lang.Object? IValueFormatter.Format(Java.Lang.Object? update) =>
            Format(((Java.Lang.Double)update!).DoubleValue());
    }

    partial class TimeRemainingFormatter : IValueFormatter
    {
        Java.Lang.Object? IValueFormatter.Format(Java.Lang.Object? update) =>
            Format(((Java.Lang.Double)update!).DoubleValue());
    }
}

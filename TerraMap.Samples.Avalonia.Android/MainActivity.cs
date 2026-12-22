// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Android.App;
using Android.Content.PM;
using Avalonia.Android;

namespace TerraMap.Samples.Avalonia.Android
{
    [Activity(
        Label = "TerraMap sample",
        Theme = "@style/Theme.AppCompat.Light.NoActionBar",
        MainLauncher = true,
        ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
    public class MainActivity : AvaloniaMainActivity
    { }
}

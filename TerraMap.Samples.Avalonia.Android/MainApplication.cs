// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Android.App;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using TerraMap.Avalonia.Android;

namespace TerraMap.Samples.Avalonia.Android
{
    [Application]
    public class MainApplication : AvaloniaAndroidApplication<App>
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        { }

        protected override AppBuilder CustomizeAppBuilder(AppBuilder builder) =>
            base.CustomizeAppBuilder(builder).UseTerraMapAndroid();
    }
}

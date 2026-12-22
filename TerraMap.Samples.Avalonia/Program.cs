// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Avalonia;

namespace TerraMap.Samples.Avalonia
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] arguments) =>
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(arguments);

        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace();
    }
}

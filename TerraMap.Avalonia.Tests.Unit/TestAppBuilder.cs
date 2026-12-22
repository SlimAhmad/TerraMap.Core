// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Avalonia;
using Avalonia.Headless;
using TerraMap.Avalonia.Tests.Unit;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

namespace TerraMap.Avalonia.Tests.Unit
{
    public static class TestAppBuilder
    {
        public static AppBuilder BuildAvaloniaApp()
        {
            var headlessOptions = new AvaloniaHeadlessPlatformOptions();
            headlessOptions.UseHeadlessDrawing = false;

            return AppBuilder.Configure<Application>()
                .UseSkia()
                    .UseHeadless(headlessOptions);
        }
    }
}

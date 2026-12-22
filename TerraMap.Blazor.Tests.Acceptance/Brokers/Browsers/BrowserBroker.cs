// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace TerraMap.Blazor.Tests.Acceptance.Brokers.Browsers
{
    /// <summary>
    /// Runs one browser for all tests. It's the installed Chrome, or the program that the
    /// environment variable TERRAMAP_BROWSER_PATH names.
    /// </summary>
    public sealed class BrowserBroker : IAsyncLifetime
    {
        private IPlaywright playwright;
        private IBrowser browser;

        public async ValueTask InitializeAsync()
        {
            string browserPath = Environment.GetEnvironmentVariable("TERRAMAP_BROWSER_PATH");
            this.playwright = await Playwright.CreateAsync();

            this.browser = await this.playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Args = ["--enable-unsafe-swiftshader"],
                Channel = browserPath is null ? "chrome" : null,
                ExecutablePath = browserPath
            });
        }

        public async ValueTask<IPage> OpenPageAsync(string url, int width, int height)
        {
            IPage page = await this.browser.NewPageAsync(new BrowserNewPageOptions
            {
                ViewportSize = new ViewportSize { Width = width, Height = height }
            });

            await page.GotoAsync(url);

            return page;
        }

        public async ValueTask DisposeAsync()
        {
            await this.browser.DisposeAsync();
            this.playwright.Dispose();
        }
    }
}

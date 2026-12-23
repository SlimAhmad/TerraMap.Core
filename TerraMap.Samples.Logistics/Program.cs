// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Samples.Logistics.Brokers.Deliveries;
using TerraMap.Samples.Logistics.Views;

namespace TerraMap.Samples.Logistics
{
    public static class Program
    {
        public static void Main(string[] arguments)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(arguments);
            builder.Services.AddSingleton<DeliveryBroker>();
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();
            WebApplication webApplication = builder.Build();
            webApplication.UseAntiforgery();
            webApplication.MapStaticAssets();
            webApplication.MapRazorComponents<App>().AddInteractiveServerRenderMode();
            webApplication.Run();
        }
    }
}

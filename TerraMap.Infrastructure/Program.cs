// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Infrastructure.Services;

namespace TerraMap.Infrastructure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var scriptGenerationService = new ScriptGenerationService();

            scriptGenerationService.GenerateBuildScript(
                branchName: "main",
                projectName: "TerraMap.Core",
                dotNetVersion: "11.0.100");

            scriptGenerationService.GenerateIntegrationScript(
                branchName: "main",
                dotNetVersion: "11.0.100");

            scriptGenerationService.GenerateMobileScript(
                branchName: "main",
                dotNetVersion: "11.0.100");

            scriptGenerationService.GenerateReleaseScript(
                dotNetVersion: "11.0.100");

            scriptGenerationService.GeneratePrLintScript();
        }
    }
}

// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using ADotNet.Clients;
using ADotNet.Clients.Builders;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets;

namespace TerraMap.Infrastructure.Services
{
    internal class ScriptGenerationService
    {
        private const string WorkflowsPath = "../../../../.github/workflows";
        private readonly ADotNetClient adotNetClient;

        public ScriptGenerationService()
        {
            this.adotNetClient = new ADotNetClient();
            Directory.CreateDirectory(WorkflowsPath);
        }

        public void GenerateBuildScript(
            string branchName,
            string projectName,
            string dotNetVersion)
        {
            GitHubPipelineBuilder.CreateNewPipeline()
                .SetName(projectName)
                .OnPush(branchName)
                .OnPullRequest(branchName)

                .AddJob("build", job => job
                    .WithName("Build & Tests")
                    .RunsOn(BuildMachines.UbuntuLatest)
                    .AddCheckoutStep("Check out")
                    .AddSetupDotNetStep(dotNetVersion)
                    .AddRestoreStep()
                    .AddBuildStep()
                    .AddTestStep(
                        name: "Test - Core Unit",
                        command:
                            "dotnet test TerraMap.Core.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Core Acceptance",
                        command:
                            "dotnet test TerraMap.Core.Tests.Acceptance " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - OpenStreetMap Unit",
                        command:
                            "dotnet test TerraMap.Providers.OpenStreetMap.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - OpenStreetMap Acceptance",
                        command:
                            "dotnet test TerraMap.Providers.OpenStreetMap.Tests.Acceptance " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Raster Unit",
                        command:
                            "dotnet test TerraMap.Rendering.Raster.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Raster Acceptance",
                        command:
                            "dotnet test TerraMap.Rendering.Raster.Tests.Acceptance " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Avalonia Unit",
                        command:
                            "dotnet test TerraMap.Avalonia.Tests.Unit " +
                            "--no-build --verbosity normal"))

                .SaveToFile($"{WorkflowsPath}/build.yml");
        }

        public void GeneratePrLintScript()
        {
            var githubPipeline = new GithubPipeline
            {
                Name = "PR Linter",

                OnEvents = new Events
                {
                    PullRequest = new PullRequestEvent
                    {
                        Types = ["opened", "edited", "synchronize", "reopened"]
                    }
                },

                Jobs = new Dictionary<string, Job>
                {
                    {
                        "label",
                        new LabelJobV3(runsOn: BuildMachines.UbuntuLatest)
                        {
                            Name = "Label"
                        }
                    }
                }
            };

            this.adotNetClient.SerializeAndWriteToFile(
                adoPipeline: githubPipeline,
                path: $"{WorkflowsPath}/prLinter.yml");
        }
    }
}

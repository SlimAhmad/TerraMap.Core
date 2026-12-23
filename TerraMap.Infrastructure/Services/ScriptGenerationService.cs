// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using ADotNet.Clients;
using ADotNet.Clients.Builders;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks.SetupDotNetTaskV5s;
using TerraMap.Infrastructure.Models;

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
                        name: "Test - Mapbox Unit",
                        command:
                            "dotnet test TerraMap.Providers.Mapbox.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Mapbox Acceptance",
                        command:
                            "dotnet test TerraMap.Providers.Mapbox.Tests.Acceptance " +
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
                        name: "Test - OSRM Unit",
                        command:
                            "dotnet test TerraMap.Providers.Osrm.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - OSRM Acceptance",
                        command:
                            "dotnet test TerraMap.Providers.Osrm.Tests.Acceptance " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Nominatim Unit",
                        command:
                            "dotnet test TerraMap.Providers.Nominatim.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Nominatim Acceptance",
                        command:
                            "dotnet test TerraMap.Providers.Nominatim.Tests.Acceptance " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Valhalla Unit",
                        command:
                            "dotnet test TerraMap.Providers.Valhalla.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Valhalla Acceptance",
                        command:
                            "dotnet test TerraMap.Providers.Valhalla.Tests.Acceptance " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Location Feed Unit",
                        command:
                            "dotnet test TerraMap.Providers.LocationFeed.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Location Feed Acceptance",
                        command:
                            "dotnet test TerraMap.Providers.LocationFeed.Tests.Acceptance " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Navigation Unit",
                        command:
                            "dotnet test TerraMap.Navigation.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Navigation Acceptance",
                        command:
                            "dotnet test TerraMap.Navigation.Tests.Acceptance " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Mapbox Renderer Unit",
                        command:
                            "dotnet test TerraMap.Rendering.Mapbox.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - MapLibre Styles Unit",
                        command:
                            "dotnet test TerraMap.Rendering.MapLibre.Styles.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - MapLibre Unit",
                        command:
                            "dotnet test TerraMap.Rendering.MapLibre.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddGenericStep(
                        name: "Install Software Graphics Driver",
                        runCommand:
                            "sudo apt-get update && " +
                            "sudo apt-get install --yes mesa-vulkan-drivers")
                    .AddTestStep(
                        name: "Test - MapLibre Acceptance",
                        command:
                            "dotnet test TerraMap.Rendering.MapLibre.Tests.Acceptance " +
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
                        name: "Test - Skia Unit",
                        command:
                            "dotnet test TerraMap.Rendering.Skia.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Views Unit",
                        command:
                            "dotnet test TerraMap.Views.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Avalonia Unit",
                        command:
                            "dotnet test TerraMap.Avalonia.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Blazor Unit",
                        command:
                            "dotnet test TerraMap.Blazor.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Blazor Acceptance",
                        command:
                            "dotnet test TerraMap.Blazor.Tests.Acceptance " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Maui Unit",
                        command:
                            "dotnet test TerraMap.Maui.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Packages Acceptance",
                        command:
                            "dotnet test TerraMap.Packages.Tests.Acceptance " +
                            "--no-build --verbosity normal"))

                .SaveToFile($"{WorkflowsPath}/build.yml");
        }

        public void GenerateIntegrationScript(string branchName, string dotNetVersion)
        {
            var githubPipeline = new GithubPipeline
            {
                Name = "Integration Tests",

                OnEvents = new ScheduledEvents
                {
                    PullRequest = new PathPullRequestEvent
                    {
                        Branches = [branchName],
                        Paths = ["TerraMap.Providers.*/**", "TerraMap.Tests.Integration*/**"]
                    },

                    Schedule = [new Schedule { Cron = "0 2 * * *" }]
                },

                Jobs = new Dictionary<string, Job>
                {
                    {
                        "integration",
                        new Job
                        {
                            Name = "Integration Tests",
                            RunsOn = BuildMachines.UbuntuLatest,
                            Steps = CreateIntegrationSteps(dotNetVersion)
                        }
                    }
                }
            };

            this.adotNetClient.SerializeAndWriteToFile(
                adoPipeline: githubPipeline,
                path: $"{WorkflowsPath}/integration.yml");
        }

        public void GenerateMobileScript(string branchName, string dotNetVersion)
        {
            var githubPipeline = new GithubPipeline
            {
                Name = "Mobile Bindings",

                OnEvents = new Events
                {
                    PullRequest = new PathPullRequestEvent
                    {
                        Branches = [branchName],

                        Paths =
                        [
                            "Directory.*.props",
                            "TerraMap.Abstractions/**",
                            "TerraMap.Avalonia/**",
                            "TerraMap.Avalonia.Android/**",
                            "TerraMap.Bindings.*/**",
                            "TerraMap.Core/**",
                            "TerraMap.Maui/**",
                            "TerraMap.Maui.Android/**",
                            "TerraMap.Mobile/**",
                            "TerraMap.Providers.OpenStreetMap/**",
                            "TerraMap.Rendering.Mapbox*/**",
                            "TerraMap.Rendering.MapLibre.Styles/**",
                            "TerraMap.Rendering.Raster/**",
                            "TerraMap.Rendering.Skia/**",
                            "TerraMap.Samples.Avalonia*/**",
                            "TerraMap.Samples.Maui/**",
                            "TerraMap.Views/**"
                        ]
                    }
                },

                Jobs = new Dictionary<string, Job>
                {
                    {
                        "android",
                        new Job
                        {
                            Name = "Android",
                            RunsOn = BuildMachines.UbuntuLatest,
                            Steps = CreateAndroidSteps(dotNetVersion)
                        }
                    },
                    {
                        "ios",
                        new Job
                        {
                            Name = "iOS",
                            RunsOn = "xcode-27",

                            EnvironmentVariables = new Dictionary<string, string>
                            {
                                { "DEVELOPER_DIR", "/Applications/Xcode_27.3.app/Contents/Developer" }
                            },

                            Steps = CreateAppleSteps(dotNetVersion)
                        }
                    }
                }
            };

            this.adotNetClient.SerializeAndWriteToFile(
                adoPipeline: githubPipeline,
                path: $"{WorkflowsPath}/mobile.yml");
        }

        public void GenerateReleaseScript(string dotNetVersion)
        {
            var githubPipeline = new GithubPipeline
            {
                Name = "Release",

                OnEvents = new ReleaseEvents
                {
                    Release = new ReleaseEvent { Types = ["published"] }
                },

                Jobs = new Dictionary<string, Job>
                {
                    {
                        "publish",
                        new Job
                        {
                            Name = "Publish To NuGet",
                            RunsOn = BuildMachines.UbuntuLatest,
                            Environment = "release",

                            Permissions = new Dictionary<string, string>
                            {
                                { "contents", "read" },
                                { "id-token", "write" }
                            },

                            Steps = CreateReleaseSteps(dotNetVersion)
                        }
                    }
                }
            };

            this.adotNetClient.SerializeAndWriteToFile(
                adoPipeline: githubPipeline,
                path: $"{WorkflowsPath}/release.yml");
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

        private static List<GithubTask> CreateAppleSteps(string dotNetVersion)
        {
            return
            [
                new CheckoutTaskV5 { Name = "Check out" },

                new SetupDotNetTaskV5
                {
                    Name = "Setup .Net",
                    With = new TargetDotNetVersionV5 { DotNetVersion = dotNetVersion }
                },

                new TestTask
                {
                    Name = "Install iOS Workload",
                    Run = "dotnet workload install ios"
                },

                new TestTask
                {
                    Name = "Test - Mapbox iOS Acceptance",
                    Run = "dotnet test TerraMap.Bindings.Mapbox.iOS.Tests.Acceptance --verbosity normal"
                }
            ];
        }

        private static List<GithubTask> CreateAndroidSteps(string dotNetVersion)
        {
            return
            [
                new CheckoutTaskV5 { Name = "Check out" },

                new SetupDotNetTaskV5
                {
                    Name = "Setup .Net",
                    With = new TargetDotNetVersionV5 { DotNetVersion = dotNetVersion }
                },

                new TestTask
                {
                    Name = "Install Android Workloads",
                    Run = "dotnet workload install android maui-android"
                },

                new TestTask
                {
                    Name = "Install Android SDK",

                    Run =
                        "dotnet build TerraMap.Bindings.Mapbox.Android " +
                        "--target:InstallAndroidDependencies " +
                        "--property:AndroidSdkDirectory=$ANDROID_HOME " +
                        "--property:AcceptAndroidSdkLicenses=true"
                },

                new TestTask
                {
                    Name = "Test - Mapbox Android Acceptance",
                    Run = "dotnet test TerraMap.Bindings.Mapbox.Android.Tests.Acceptance --verbosity normal"
                },

                new TestTask
                {
                    Name = "Test - Mapbox Android Renderer Acceptance",
                    Run = "dotnet test TerraMap.Rendering.Mapbox.Android.Tests.Acceptance --verbosity normal"
                },

                new TestTask
                {
                    Name = "Build Maui Sample",
                    Run = "dotnet build TerraMap.Samples.Maui"
                },

                new TestTask
                {
                    Name = "Build Avalonia Sample",
                    Run = "dotnet build TerraMap.Samples.Avalonia.Android"
                }
            ];
        }

        private static List<GithubTask> CreateIntegrationSteps(string dotNetVersion)
        {
            return
            [
                new CheckoutTaskV5 { Name = "Check out" },

                new SetupDotNetTaskV5
                {
                    Name = "Setup .Net",
                    With = new TargetDotNetVersionV5 { DotNetVersion = dotNetVersion }
                },

                new TestTask
                {
                    Name = "Test - Integration",
                    Run = "dotnet test TerraMap.Tests.Integration --verbosity normal"
                }
            ];
        }

        private static List<GithubTask> CreateReleaseSteps(string dotNetVersion)
        {
            return
            [
                new CheckoutTaskV5 { Name = "Check out" },

                new SetupDotNetTaskV5
                {
                    Name = "Setup .Net",
                    With = new TargetDotNetVersionV5 { DotNetVersion = dotNetVersion }
                },

                new TestTask
                {
                    Name = "Build",
                    Run = "dotnet build TerraMap.slnx --configuration Release -p:Version=${GITHUB_REF_NAME#v}"
                },

                new TestTask
                {
                    Name = "Test - Core Unit",

                    Run =
                        "dotnet test TerraMap.Core.Tests.Unit " +
                        "--no-build --configuration Release --verbosity normal"
                },

                new TestTask
                {
                    Name = "Test - Packages Acceptance",

                    Run =
                        "dotnet test TerraMap.Packages.Tests.Acceptance " +
                        "--no-build --configuration Release --verbosity normal"
                },

                new TestTask
                {
                    Name = "Pack",

                    Run =
                        "dotnet pack TerraMap.slnx --no-build --configuration Release " +
                        "--output packages -p:Version=${GITHUB_REF_NAME#v}"
                },

                new GithubTask
                {
                    Name = "Log in to NuGet",
                    Id = "login",
                    Uses = "NuGet/login@v1",

                    With = new Dictionary<string, string>
                    {
                        { "user", "${{ secrets.NUGET_USER }}" }
                    }
                },

                new GithubTask
                {
                    Name = "Publish",

                    EnvironmentVariables = new Dictionary<string, string>
                    {
                        { "NUGET_API_KEY", "${{ steps.login.outputs.NUGET_API_KEY }}" }
                    },

                    Run =
                        "dotnet nuget push \"packages/*.nupkg\" --api-key \"$NUGET_API_KEY\" " +
                        "--source https://api.nuget.org/v3/index.json --skip-duplicate"
                }
            ];
        }
    }
}

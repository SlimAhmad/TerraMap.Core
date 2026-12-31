// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using ADotNet.Clients;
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
            var githubPipeline = new GithubPipeline
            {
                Name = projectName,

                OnEvents = new Events
                {
                    Push = new PushEvent { Branches = [branchName] },

                    PullRequest = new PullRequestEvent
                    {
                        // A merged pull request is a closed one. The release jobs need it.
                        Types = ["opened", "synchronize", "reopened", "closed"],
                        Branches = [branchName]
                    }
                },

                Jobs = new Dictionary<string, Job>
                {
                    {
                        "build",
                        new Job
                        {
                            Name = "Build & Tests",
                            RunsOn = BuildMachines.UbuntuLatest,
                            If = $"github.event.action != 'closed' || ({CreateReleaseCondition(branchName)})",
                            Steps = CreateBuildSteps(dotNetVersion)
                        }
                    },
                    {
                        "add_tag",
                        new Job
                        {
                            Name = "Tag And Release",
                            RunsOn = BuildMachines.UbuntuLatest,
                            Needs = ["build"],
                            If = $"needs.build.result == 'success' && {CreateReleaseCondition(branchName)}",

                            Permissions = new Dictionary<string, string>
                            {
                                { "contents", "write" }
                            },

                            Steps = CreateTagSteps(dotNetVersion)
                        }
                    },
                    {
                        "publish",
                        new Job
                        {
                            Name = "Publish To NuGet",
                            RunsOn = BuildMachines.UbuntuLatest,
                            Needs = ["add_tag"],
                            If = "needs.add_tag.result == 'success'",
                            Environment = "release",
                            EnvironmentVariables = CreateAndroidVariables(),

                            Permissions = new Dictionary<string, string>
                            {
                                { "contents", "read" },
                                { "id-token", "write" }
                            },

                            Steps = CreatePublishSteps(dotNetVersion)
                        }
                    }
                }
            };

            this.adotNetClient.SerializeAndWriteToFile(
                adoPipeline: githubPipeline,
                path: $"{WorkflowsPath}/build.yml");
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
                            "Directory.Build.targets",
                            "TerraMap.Abstractions/**",
                            "TerraMap.Avalonia/**",
                            "TerraMap.Avalonia.Android/**",
                            "TerraMap.Bindings.*/**",
                            "TerraMap.Core/**",
                            "TerraMap.Maui/**",
                            "TerraMap.Maui.Android/**",
                            "TerraMap.Markers/**",
                            "TerraMap.Mobile/**",
                            "TerraMap.Navigation/**",
                            "TerraMap.Packages*/**",
                            "TerraMap.Providers.LocationFeed/**",
                            "TerraMap.Providers.Mapbox*/**",
                            "TerraMap.Providers.Nominatim/**",
                            "TerraMap.Providers.OpenStreetMap/**",
                            "TerraMap.Providers.Osrm/**",
                            "TerraMap.Providers.Valhalla/**",
                            "TerraMap.Providers.Vroom/**",
                            "TerraMap.Rendering.Mapbox*/**",
                            "TerraMap.Rendering.MapLibre.Styles/**",
                            "TerraMap.Rendering.Raster/**",
                            "TerraMap.Rendering.Skia/**",
                            "TerraMap.Samples.Avalonia*/**",
                            "TerraMap.Samples.Maui/**",
                            "TerraMap.Setups/**",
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
                    }
                }
            };

            this.adotNetClient.SerializeAndWriteToFile(
                adoPipeline: githubPipeline,
                path: $"{WorkflowsPath}/mobile.yml");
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

                CreateInstallAndroidWorkloadsTask(),
                CreateInstallAndroidSdkTask(),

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
                    Name = "Test - Mapbox Android Providers Acceptance",
                    Run = "dotnet test TerraMap.Providers.Mapbox.Android.Tests.Acceptance --verbosity normal"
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
                },

                new TestTask
                {
                    Name = "Build Packages",
                    EnvironmentVariables = CreateAndroidVariables(),
                    Run = "dotnet build TerraMap.Packages/TerraMap.Packages.slnx"
                },

                new TestTask
                {
                    Name = "Test - Packages Acceptance",
                    EnvironmentVariables = CreateAndroidVariables(),
                    Run = "dotnet test TerraMap.Packages.Tests.Acceptance --verbosity normal"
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

        private static string CreateReleaseCondition(string branchName)
        {
            return "github.event.pull_request.merged && " +
                $"github.event.pull_request.base.ref == '{branchName}' && " +
                "startsWith(github.event.pull_request.title, 'RELEASES:') && " +
                "contains(github.event.pull_request.labels.*.name, 'RELEASES')";
        }

        private static List<GithubTask> CreateBuildSteps(string dotNetVersion)
        {
            return
            [
                CreateMergedCheckoutTask(),
                CreateSetupDotNetTask(dotNetVersion),
                new RestoreTask { Name = "Restore" },
                new DotNetBuildTask { Name = "Build" },
                CreateTestTask(name: "Test - Core Unit", projectName: "TerraMap.Core.Tests.Unit"),
                CreateTestTask(name: "Test - Core Acceptance", projectName: "TerraMap.Core.Tests.Acceptance"),
                CreateTestTask(name: "Test - Mapbox Unit", projectName: "TerraMap.Providers.Mapbox.Tests.Unit"),

                CreateTestTask(
                    name: "Test - Mapbox Acceptance",
                    projectName: "TerraMap.Providers.Mapbox.Tests.Acceptance"),

                CreateTestTask(
                    name: "Test - OpenStreetMap Unit",
                    projectName: "TerraMap.Providers.OpenStreetMap.Tests.Unit"),

                CreateTestTask(
                    name: "Test - OpenStreetMap Acceptance",
                    projectName: "TerraMap.Providers.OpenStreetMap.Tests.Acceptance"),

                CreateTestTask(name: "Test - OSRM Unit", projectName: "TerraMap.Providers.Osrm.Tests.Unit"),
                CreateTestTask(name: "Test - OSRM Acceptance", projectName: "TerraMap.Providers.Osrm.Tests.Acceptance"),
                CreateTestTask(name: "Test - Nominatim Unit", projectName: "TerraMap.Providers.Nominatim.Tests.Unit"),

                CreateTestTask(
                    name: "Test - Nominatim Acceptance",
                    projectName: "TerraMap.Providers.Nominatim.Tests.Acceptance"),

                CreateTestTask(name: "Test - Valhalla Unit", projectName: "TerraMap.Providers.Valhalla.Tests.Unit"),

                CreateTestTask(
                    name: "Test - Valhalla Acceptance",
                    projectName: "TerraMap.Providers.Valhalla.Tests.Acceptance"),

                CreateTestTask(name: "Test - VROOM Unit", projectName: "TerraMap.Providers.Vroom.Tests.Unit"),
                CreateTestTask(name: "Test - VROOM Acceptance", projectName: "TerraMap.Providers.Vroom.Tests.Acceptance"),

                CreateTestTask(
                    name: "Test - Location Feed Unit",
                    projectName: "TerraMap.Providers.LocationFeed.Tests.Unit"),

                CreateTestTask(
                    name: "Test - Location Feed Acceptance",
                    projectName: "TerraMap.Providers.LocationFeed.Tests.Acceptance"),

                CreateTestTask(name: "Test - Markers Unit", projectName: "TerraMap.Markers.Tests.Unit"),

                new TestTask
                {
                    Name = "Install Software Graphics Driver",
                    Run = "sudo apt-get update && sudo apt-get install --yes mesa-vulkan-drivers"
                },

                CreateTestTask(name: "Test - Markers Acceptance", projectName: "TerraMap.Markers.Tests.Acceptance"),
                CreateTestTask(name: "Test - Navigation Unit", projectName: "TerraMap.Navigation.Tests.Unit"),

                CreateTestTask(
                    name: "Test - Navigation Acceptance",
                    projectName: "TerraMap.Navigation.Tests.Acceptance"),

                CreateTestTask(
                    name: "Test - Mapbox Renderer Unit",
                    projectName: "TerraMap.Rendering.Mapbox.Tests.Unit"),

                CreateTestTask(
                    name: "Test - MapLibre Styles Unit",
                    projectName: "TerraMap.Rendering.MapLibre.Styles.Tests.Unit"),

                CreateTestTask(name: "Test - MapLibre Unit", projectName: "TerraMap.Rendering.MapLibre.Tests.Unit"),

                CreateTestTask(
                    name: "Test - MapLibre Acceptance",
                    projectName: "TerraMap.Rendering.MapLibre.Tests.Acceptance"),

                CreateTestTask(name: "Test - Raster Unit", projectName: "TerraMap.Rendering.Raster.Tests.Unit"),

                CreateTestTask(
                    name: "Test - Raster Acceptance",
                    projectName: "TerraMap.Rendering.Raster.Tests.Acceptance"),

                CreateTestTask(name: "Test - Setups Unit", projectName: "TerraMap.Setups.Tests.Unit"),
                CreateTestTask(name: "Test - Skia Unit", projectName: "TerraMap.Rendering.Skia.Tests.Unit"),
                CreateTestTask(name: "Test - Views Unit", projectName: "TerraMap.Views.Tests.Unit"),
                CreateTestTask(name: "Test - Avalonia Unit", projectName: "TerraMap.Avalonia.Tests.Unit"),
                CreateTestTask(name: "Test - Blazor Unit", projectName: "TerraMap.Blazor.Tests.Unit"),
                CreateTestTask(name: "Test - Blazor Acceptance", projectName: "TerraMap.Blazor.Tests.Acceptance"),
                CreateTestTask(name: "Test - Maui Unit", projectName: "TerraMap.Maui.Tests.Unit"),
                CreateTestTask(name: "Test - Packages Acceptance", projectName: "TerraMap.Packages.Tests.Acceptance")
            ];
        }

        private static List<GithubTask> CreateTagSteps(string dotNetVersion)
        {
            return
            [
                CreateMergedCheckoutTask(),
                CreateSetupDotNetTask(dotNetVersion),

                new GithubTask
                {
                    Name = "Extract Version",
                    Id = "extract_version",

                    Run =
                        "version_number=$(dotnet msbuild TerraMap.Core -getProperty:Version)\n" +
                        "echo \"version_number=$version_number\" | tee --append \"$GITHUB_OUTPUT\""
                },

                new GithubTask
                {
                    Name = "Extract Release Notes",
                    EnvironmentVariables = CreateVersionVariables(),

                    Run =
                        "awk -v version=\"$VERSION\" '/^## /{found=($2==version);next} found' " +
                        "CHANGELOG.md | tee release-notes.md\n" +
                        "grep --quiet '[^[:space:]]' release-notes.md"
                },

                new GithubTask
                {
                    Name = "Create GitHub Tag And Release",

                    EnvironmentVariables = new Dictionary<string, string>(CreateVersionVariables())
                    {
                        { "GH_TOKEN", "${{ github.token }}" }
                    },

                    Run =
                        "case \"$VERSION\" in *-*) prerelease=true;; *) prerelease=false;; esac\n" +
                        "gh release create \"v$VERSION\" --target \"$(git rev-parse HEAD)\" " +
                        "--title \"Release - v$VERSION\" --notes-file release-notes.md --prerelease=$prerelease"
                }
            ];
        }

        private static List<GithubTask> CreatePublishSteps(string dotNetVersion)
        {
            return
            [
                CreateMergedCheckoutTask(),
                CreateSetupDotNetTask(dotNetVersion),
                CreateInstallAndroidWorkloadsTask(),
                CreateInstallAndroidSdkTask(),

                new TestTask
                {
                    Name = "Build",
                    Run = "dotnet build TerraMap.Packages/TerraMap.Packages.slnx --configuration Release"
                },

                new TestTask
                {
                    Name = "Test - Packages Acceptance",

                    Run =
                        "dotnet test TerraMap.Packages.Tests.Acceptance " +
                        "--configuration Release --verbosity normal"
                },

                new TestTask
                {
                    Name = "Pack NuGet Packages",

                    Run =
                        "dotnet pack TerraMap.Packages/TerraMap.Packages.slnx " +
                        "--no-build --configuration Release --output packages"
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
                    Name = "Push NuGet Packages",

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

        // Without a pull request, for example on a push, this is the commit that started the workflow.
        private static CheckoutTaskV5 CreateMergedCheckoutTask()
        {
            return new CheckoutTaskV5
            {
                Name = "Check out",

                With = new Dictionary<string, string>
                {
                    {
                        "ref",
                        "${{ github.event.pull_request.merged && " +
                            "github.event.pull_request.merge_commit_sha || github.sha }}"
                    }
                }
            };
        }

        private static SetupDotNetTaskV5 CreateSetupDotNetTask(string dotNetVersion)
        {
            return new SetupDotNetTaskV5
            {
                Name = "Setup .Net",
                With = new TargetDotNetVersionV5 { DotNetVersion = dotNetVersion }
            };
        }

        private static TestTask CreateInstallAndroidWorkloadsTask()
        {
            return new TestTask
            {
                Name = "Install Android Workloads",
                Run = "dotnet workload install android maui-android"
            };
        }

        private static TestTask CreateInstallAndroidSdkTask()
        {
            return new TestTask
            {
                Name = "Install Android SDK",

                Run =
                    "dotnet build TerraMap.Bindings.Mapbox.Android " +
                    "--target:InstallAndroidDependencies " +
                    "--property:AndroidSdkDirectory=$ANDROID_HOME " +
                    "--property:AcceptAndroidSdkLicenses=true"
            };
        }

        // Adds the Android parts to the packages.
        private static Dictionary<string, string> CreateAndroidVariables()
        {
            return new Dictionary<string, string>
            {
                { "TerraMapAndroid", "true" }
            };
        }

        private static TestTask CreateTestTask(string name, string projectName)
        {
            return new TestTask
            {
                Name = name,
                Run = $"dotnet test {projectName} --no-build --verbosity normal"
            };
        }

        private static Dictionary<string, string> CreateVersionVariables()
        {
            return new Dictionary<string, string>
            {
                { "VERSION", "${{ steps.extract_version.outputs.version_number }}" }
            };
        }
    }
}

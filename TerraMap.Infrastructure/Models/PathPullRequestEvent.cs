// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using ADotNet.Models.Pipelines.GithubPipelines.DotNets;

namespace TerraMap.Infrastructure.Models
{
    internal class PathPullRequestEvent : PullRequestEvent
    {
        public string[] Paths { get; set; }
    }
}

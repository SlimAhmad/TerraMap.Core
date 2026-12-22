// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets;
using YamlDotNet.Serialization;

namespace TerraMap.Infrastructure.Models
{
    internal class ScheduledEvents : Events
    {
        [YamlMember(Order = 1)]
        public List<Schedule> Schedule { get; set; }
    }
}

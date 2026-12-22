// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace TerraMap.Core.Tests.Unit.Architectures
{
    public partial class ServiceDependencyTests
    {
        private const string BrokersLayer = "Brokers";
        private const string ClientsLayer = "Clients";

        private static readonly string[] supportBrokerNames =
        [
            "IDateTimeBroker",
            "IGeometryBroker",
            "ILoggingBroker"
        ];

        private static readonly Dictionary<string, (string[] Layers, int Minimum, int Maximum)> layerRules =
            new Dictionary<string, (string[] Layers, int Minimum, int Maximum)>
            {
                ["Foundations"] = ([BrokersLayer], 1, 1),
                ["Processings"] = (["Foundations"], 1, 1),
                ["Orchestrations"] = (["Foundations", "Processings"], 2, 3),
                ["Coordinations"] = (["Orchestrations"], 2, 3),
                ["Managements"] = (["Coordinations"], 2, 3),
                ["UberManagements"] = (["Managements"], 2, 3),
                ["Views"] = ([ClientsLayer], 1, 1)
            };

        private static IEnumerable<string> GetDependencyViolations(Type serviceType)
        {
            string serviceLayer = GetLayer(serviceType);

            if (!layerRules.TryGetValue(serviceLayer, out var layerRule))
            {
                return [$"{serviceType.Name} is in unknown service layer '{serviceLayer}'."];
            }

            ConstructorInfo[] constructors = serviceType.GetConstructors(
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            return constructors.SelectMany(constructor =>
                GetConstructorViolations(serviceType, constructor, layerRule));
        }

        private static IEnumerable<string> GetConstructorViolations(
            Type serviceType,
            ConstructorInfo constructor,
            (string[] Layers, int Minimum, int Maximum) layerRule)
        {
            string[] dependencyLayers = constructor.GetParameters()
                .Where(parameter => !supportBrokerNames.Contains(parameter.ParameterType.Name))
                    .Select(parameter => GetLayer(parameter.ParameterType))
                        .ToArray();

            if (dependencyLayers.Length < layerRule.Minimum || dependencyLayers.Length > layerRule.Maximum)
            {
                yield return $"{serviceType.Name} has {dependencyLayers.Length} dependencies, " +
                    $"expected {layerRule.Minimum} to {layerRule.Maximum}.";
            }

            if (dependencyLayers.Distinct().Count() > 1)
            {
                yield return $"{serviceType.Name} mixes layers: {string.Join(", ", dependencyLayers)}.";
            }

            foreach (string dependencyLayer in dependencyLayers.Except(layerRule.Layers))
            {
                yield return $"{serviceType.Name} can't depend on layer '{dependencyLayer}'.";
            }
        }

        private static string GetLayer(Type type)
        {
            string[] namespaceParts = (type.Namespace ?? string.Empty).Split('.');
            int servicesIndex = Array.IndexOf(namespaceParts, "Services");

            if (servicesIndex >= 0)
            {
                return namespaceParts.ElementAtOrDefault(servicesIndex + 1) ?? string.Empty;
            }

            return new[] { BrokersLayer, ClientsLayer }
                .FirstOrDefault(layer => namespaceParts.Contains(layer)) ?? string.Empty;
        }
    }
}

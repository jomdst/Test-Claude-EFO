using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace EFO.LD.Lambda.Base
{
    public class ConfigurationFactory
    {
        private static IConfigurationRoot _config;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        static ConfigurationFactory()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        {
            Initialize();
        }

        private static void Initialize()
        {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddEnvironmentVariables()
                .AddCommandLine(Environment.GetCommandLineArgs());

            _config = builder.Build();
        }

        public static TConfig GetConfig<TConfig>(string configName) where TConfig : class, new()
        {
            var config = new TConfig();

            var section = _config.GetSection(configName);
            if (section == null || !section.Exists()) throw new InvalidOperationException($"Section {configName} not found");
            section.Bind(config);

            return config;
        }
    }
}

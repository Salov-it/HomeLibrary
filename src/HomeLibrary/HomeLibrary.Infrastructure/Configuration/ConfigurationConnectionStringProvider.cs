using HomeLibrary.Infrastructure.Database;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Infrastructure.Configuration
{
    public sealed class ConfigurationConnectionStringProvider : IConnectionStringProvider
    {
        private readonly IConfiguration _config;

        public ConfigurationConnectionStringProvider(IConfiguration config)
        {
            _config = config;
        }

        public string GetConnectionString()
        {
            var cs = _config.GetConnectionString("HomeLibrary");

            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException("Connection string 'HomeLibrary' not found.");

            return cs;
        }
    }
}

using HomeLibrary.Infrastructure.Database;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Infrastructure.Configuration
{
    public sealed class AppSettingsConnectionStringProvider : IConnectionStringProvider
    {
        private readonly IConfiguration _configuration;

        public AppSettingsConnectionStringProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetConnectionString()
        {
            return _configuration.GetConnectionString("HomeLibrary")
                ?? throw new InvalidOperationException("Connection string 'HomeLibrary' not found in appsettings.json.");
        }
    }
}

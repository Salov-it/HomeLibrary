using HomeLibrary.Infrastructure.Database;
using System.Configuration;

namespace HomeLibrary.Infrastructure.Configuration
{
    public sealed class WebConfigConnectionStringProvider : IConnectionStringProvider
    {
        public string GetConnectionString()
        {
            var cs = System.Configuration.ConfigurationManager
                .ConnectionStrings["HomeLibrary"]?.ConnectionString;

            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException("Connection string 'HomeLibrary' not found in web.config.");

            return cs;
        }
    }
}

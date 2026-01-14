using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Infrastructure.Database
{
    public interface IConnectionStringProvider
    {
        string GetConnectionString();
    }
}

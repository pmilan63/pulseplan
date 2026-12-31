using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace REPOSITORY.Interfaces
{
    public interface IHealthInterface
    {
        public Task<bool> CheckDatabaseConnectionAsync();
    }

}
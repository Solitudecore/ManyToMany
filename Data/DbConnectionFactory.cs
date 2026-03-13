using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyToMany.Data
{
    public class DbConnectionFactory
    {
        string connectionString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ManyToManyDb;Trusted_Connection=True";

        public IDbConnection Create()
        {
            return new SqlConnection(connectionString);
        }
    }
}

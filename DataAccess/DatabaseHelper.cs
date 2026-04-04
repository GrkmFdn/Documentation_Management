using System;
using System.Configuration;
using System.Data.SqlClient;

namespace STDERP_EYS.DataAccess
{
    public static class DatabaseHelper
    {
        public static string GetConnectionString()
        {
            return App.ConnStr;
            //return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }
    }
}

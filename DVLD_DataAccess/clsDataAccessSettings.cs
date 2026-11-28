using System;
using System.Configuration;

namespace AccessSettings_DataAccess
{
    static class clsDataAccessSettings
    {
        public static string ConnectionString = ConfigurationManager.ConnectionStrings["DVLD"].ConnectionString;
    }
}

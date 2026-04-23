using MySql.Data.MySqlClient;

namespace MagasinVetementsApp.config
{
    public class DataBase
    {
        private static string connString = "server=localhost;user=root;password=;database=magasin_vetements";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connString);
        }
    }
}

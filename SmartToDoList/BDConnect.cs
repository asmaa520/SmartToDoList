using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SmartToDoList
{
    internal class BDConnect
    {
        private static string connectionString = "server=localhost;database=ToDoListDB;uid=root;pwd=123456";
        private MySqlConnection connection = new MySqlConnection(connectionString);
        public MySqlConnection GetConnection()
        {
            return connection;
        }
        public void OpenConnection()
        {

            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
            }

        }
        public void CloseConnection()
        {
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
    }
}

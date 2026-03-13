using System;
using Microsoft.Data.SqlClient;
using MySqlConnector;

namespace PruebaConexiones
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== INICIANDO PRUEBA DE CONTENEDORES ===\n");

            // Cadenas de conexión directas
            string cadenaSQL = "Server=localhost;Database=TiendaDB_SQL;Integrated Security=True;TrustServerCertificate=True;";
            string cadenaMariaDB = "Server=localhost;Port=3307;Database=TiendaDB_MariaDB;User Id=root;Password=AdminP@ssw0rd2026!;";

            ProbarSQLServer(cadenaSQL);
            Console.WriteLine("\n------------------------------------------------\n");
            ProbarMariaDB(cadenaMariaDB);

            Console.WriteLine("\n=== PRUEBA FINALIZADA ===");
            Console.ReadLine();
        }

        static void ProbarSQLServer(string conexion)
        {
            Console.WriteLine(">> Conectando a SQL SERVER 2022...");
            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();
                    Console.WriteLine("Conexión exitosa a SQL Server. Consultando Productos:\n");

                    string query = "SELECT Id, Nombre, Precio FROM Productos";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Console.WriteLine($"ID: {reader["Id"]} | Nombre: {reader["Nombre"]} | Precio: ${reader["Precio"]}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en SQL Server: " + ex.Message);
            }
        }

        static void ProbarMariaDB(string conexion)
        {
            Console.WriteLine(">> Conectando a MARIADB...");
            try
            {
                using (MySqlConnection cn = new MySqlConnection(conexion))
                {
                    cn.Open();
                    Console.WriteLine("Conexión exitosa a MariaDB. Consultando Productos:\n");

                    string query = "SELECT Id, Nombre, Precio FROM Productos";
                    using (MySqlCommand cmd = new MySqlCommand(query, cn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Console.WriteLine($"ID: {reader["Id"]} | Nombre: {reader["Nombre"]} | Precio: ${reader["Precio"]}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en MariaDB: " + ex.Message);
            }
        }
    }
}
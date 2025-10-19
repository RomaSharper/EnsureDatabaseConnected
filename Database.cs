using System.Data.SqlClient;
using System.Data.SQLite;
using System.Diagnostics;
using System.Windows;
using MySql.Data.MySqlClient;
using Npgsql;
using Oracle.ManagedDataAccess.Client;

namespace EnsureDatabaseConnected;

public class Database(string name, string imageSource)
{
    public string Name { get; set; } = name;
    public string ImageSource { get; set; } = imageSource;
    public static List<Database> Databases { get; private set; } = null!;
    
    static Database() => FillDatabases();
    
    private static void FillDatabases() => Databases =
        [
            new Database("MySQL", "/Icons/Databases/MySQLDark.svg"),
            new Database("Microsoft SQL Server", "/Icons/Databases/SQLServerDark.svg"),
            new Database("PostgreSQL", "/Icons/Databases/PostgreSQLDark.svg"),
            new Database("SQLite", "/Icons/Databases/SQLiteDark.svg")
        ];

    public override string ToString() => Name;

    public static async Task<bool> TryConnectOracle(string connectionString)
    {
        try
        {
            Console.WriteLine(connectionString);
            await new OracleConnection(connectionString).OpenAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static async Task<bool> TryConnectMySql(string connectionString)
    {
        try
        {
            Console.WriteLine(connectionString);
            await new MySqlConnection(connectionString).OpenAsync();
            return true;
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message);
            Console.WriteLine(e.StackTrace);
            return false;
        }
    }

    public static async Task<bool> TryConnectSqlServer(string connectionString)
    {
        try
        {
            Console.WriteLine(connectionString);
            await new SqlConnection(connectionString).OpenAsync();
            return true;
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message);
            Console.WriteLine(e.StackTrace);
            return false;
        }
    }

    public static async Task<bool> TryConnectPostgres(string connectionString)
    {
        try
        {
            Console.WriteLine(connectionString);
            await new NpgsqlConnection(connectionString).OpenAsync();
            return true;
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message);
            Console.WriteLine(e.StackTrace);
            return false;
        }
    }

    public static async Task<bool> TryConnectSqlite(string connectionString)
    {
        try
        {
            Console.WriteLine(connectionString);
            await new SQLiteConnection(connectionString).OpenAsync();
            return true;
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message);
            Console.WriteLine(e.StackTrace);
            return false;
        }
    }
}
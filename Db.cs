using System.Data;
using MySql.Data.MySqlClient;
namespace RiceCount;

static class Session { public static string Username, Role; }

static class Db
{
    public const string connectionString = "Server=localhost;Port=3306;Database=ricecount3;Uid=root;Pwd=;";

    public static MySqlConnection Open() { var connection = new MySqlConnection(connectionString); connection.Open(); return connection; }

    static MySqlCommand CreateCommand(MySqlConnection connection, string sql, (string, object)[] parameters)
    {
        var command = new MySqlCommand(sql, connection);
        foreach (var (paramName, paramValue) in parameters) command.Parameters.AddWithValue(paramName, paramValue);
        return command;
    }

    public static DataTable Query(string sql, params (string, object)[] parameters)
    {
        using var connection = Open(); using var command = CreateCommand(connection, sql, parameters);
        var table = new DataTable(); using var adapter = new MySqlDataAdapter(command); adapter.Fill(table); return table;
    }
    public static int Exec(string sql, params (string, object)[] parameters)
    { using var connection = Open(); using var command = CreateCommand(connection, sql, parameters); return command.ExecuteNonQuery(); }

    public static object Scalar(string sql, params (string, object)[] parameters)
    { using var connection = Open(); using var command = CreateCommand(connection, sql, parameters); return command.ExecuteScalar(); }

    public static int MinStock()
    {
        var result = Scalar("SELECT setting_value FROM settings WHERE name='min_stock'");
        return result == null ? 20 : Convert.ToInt32(result);
    }

    public static DataTable Products(string searchText = "") => Query(
        "SELECT product_code AS `Product ID`, name AS `Rice Product Name`, category AS `Category`, " +
        "price AS `Price (₱)`, quantity AS `Available Qty` FROM products " +
        "WHERE product_code LIKE @s OR name LIKE @s ORDER BY product_code", ("@s", "%" + searchText + "%"));
}

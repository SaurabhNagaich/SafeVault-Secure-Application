using MySql.Data.MySqlClient;

// Generated with assistance from Microsoft Copilot
public class AuthService
{
    private readonly string connectionString = "your_connection_string";

    public bool Authenticate(string username, string password)
    {
        using var connection = new MySqlConnection(connectionString);
        string query = "SELECT PasswordHash FROM Users WHERE Username = @Username";

        var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@Username", username);

        connection.Open();
        var result = command.ExecuteScalar();

        if (result == null)
            return false;

        return PasswordHelper.VerifyPassword(password, result.ToString());
    }
}

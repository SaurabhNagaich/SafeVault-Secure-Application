using MySql.Data.MySqlClient;

public class UserRepository
{
    private readonly string connectionString = "your_connection_string";

    // Generated with assistance from Microsoft Copilot
    public void AddUser(string username, string email, string passwordHash, string role)
    {
        using var connection = new MySqlConnection(connectionString);
        string query = @"INSERT INTO Users (Username, Email, PasswordHash, Role)
                         VALUES (@Username, @Email, @PasswordHash, @Role)";

        var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@Username", username);
        command.Parameters.AddWithValue("@Email", email);
        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
        command.Parameters.AddWithValue("@Role", role);

        connection.Open();
        command.ExecuteNonQuery();
    }
}

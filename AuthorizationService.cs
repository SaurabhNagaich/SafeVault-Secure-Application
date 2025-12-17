// Generated with assistance from Microsoft Copilot
public static class AuthorizationService
{
    public static bool CanAccessAdminDashboard(string role)
    {
        return role == UserRole.Admin.ToString();
    }
}

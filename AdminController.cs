public class AdminController
{
    public string AdminDashboard(string role)
    {
        if (!AuthorizationService.CanAccessAdminDashboard(role))
            return "Access Denied";

        return "Welcome to Admin Dashboard";
    }
}

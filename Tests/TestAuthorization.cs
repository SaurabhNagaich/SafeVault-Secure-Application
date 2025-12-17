using NUnit.Framework;

[TestFixture]
public class TestAuthorization
{
    [Test]
    public void User_ShouldNotAccessAdmin()
    {
        Assert.IsFalse(AuthorizationService.CanAccessAdminDashboard("User"));
    }

    [Test]
    public void Admin_ShouldAccessAdmin()
    {
        Assert.IsTrue(AuthorizationService.CanAccessAdminDashboard("Admin"));
    }
}

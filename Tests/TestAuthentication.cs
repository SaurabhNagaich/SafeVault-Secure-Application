using NUnit.Framework;

[TestFixture]
public class TestAuthentication
{
    [Test]
    public void InvalidPassword_ShouldFail()
    {
        var auth = new AuthService();
        Assert.IsFalse(auth.Authenticate("user", "wrongpass"));
    }
}

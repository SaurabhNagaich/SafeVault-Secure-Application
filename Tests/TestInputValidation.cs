using NUnit.Framework;

[TestFixture]
public class TestInputValidation
{
    [Test]
    public void TestForSQLInjection()
    {
        string input = "' OR 1=1 --";
        string result = InputSanitizer.Sanitize(input);

        Assert.IsFalse(result.Contains("'"));
        Assert.IsFalse(result.Contains("--"));
    }

    [Test]
    public void TestForXSS()
    {
        string input = "<script>alert('xss')</script>";
        string result = InputSanitizer.Sanitize(input);

        Assert.IsFalse(result.Contains("<script>"));
    }
}

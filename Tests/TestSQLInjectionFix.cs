using NUnit.Framework;

[TestFixture]
public class TestSQLInjectionFix
{
    [Test]
    public void InjectionAttemptBlocked()
    {
        string input = "' OR 1=1 --";
        string output = InputSanitizer.Sanitize(input);

        Assert.IsFalse(output.Contains("'"));
    }
}

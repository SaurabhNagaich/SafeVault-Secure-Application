using NUnit.Framework;

[TestFixture]
public class TestXSSFix
{
    [Test]
    public void XSSBlocked()
    {
        string input = "<script>alert('attack')</script>";
        string output = InputSanitizer.Sanitize(input);

        Assert.IsFalse(output.Contains("<script>"));
    }
}

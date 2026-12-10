namespace helpDesk.Tests.Support;

public static class TestData
{
    public static string Unique(string prefix) => $"{prefix}{DateTime.Now.Ticks}";
}
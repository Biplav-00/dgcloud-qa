using NUnit.Framework;

namespace DGCloudTest.Utilities;

public static class Logger
{
    public static void Info(string message)
    {
        // Write to proper NUnit console stream, which integrates nicely with TestResults/Allure
        TestContext.Progress.WriteLine($"[INFO] {message}");
    }

    public static void Warn(string message)
    {
        TestContext.Progress.WriteLine($"[WARN] {message}");
    }

    public static void Error(string message)
    {
        TestContext.Progress.WriteLine($"[ERROR] {message}");
    }
}

using System.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using workshop_csharp.Tests.Helpers;

namespace workshop_csharp.Tests;

[TestClass]
public class SmokeTests
{
    private static TestWebApplicationFactory _factory = null!;
    private HttpClient _client = null!;

    [ClassInitialize]
    public static async Task ClassInit(TestContext context)
    {
        _factory = new TestWebApplicationFactory();
        await _factory.InitializeDatabaseAsync();
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        _factory?.Dispose();
    }

    [TestInitialize]
    public void TestInit()
    {
        _client = _factory.CreateClient();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _client?.Dispose();
    }

    [TestMethod]
    public async Task Api_Starts_AndReturnsNon500()
    {
        // Arrange & Act — hit the login endpoint with an empty body (expect 400, not 500)
        var content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("/api/auth/login", content);

        // Assert — any status below 500 proves the app bootstrapped correctly
        Assert.IsTrue((int)response.StatusCode < 500, $"Expected non-500 status but got {response.StatusCode}");
    }
}

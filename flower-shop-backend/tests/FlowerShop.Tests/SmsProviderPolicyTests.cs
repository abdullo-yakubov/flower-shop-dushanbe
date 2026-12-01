using FlowerShop.Infrastructure.Services;

namespace FlowerShop.Tests;

public class SmsProviderPolicyTests
{
    [Theory]
    [InlineData("Mock")]
    [InlineData("mock")]
    [InlineData("MOCK")]
    public void Production_rejects_predictable_otp_provider(string provider)
    {
        Assert.Throws<InvalidOperationException>(() => SmsProviderPolicy.EnsureAllowed(provider, isDevelopment: false));
    }

    [Fact]
    public void Development_allows_mock_for_local_demo()
    {
        SmsProviderPolicy.EnsureAllowed("Mock", isDevelopment: true);
    }
}


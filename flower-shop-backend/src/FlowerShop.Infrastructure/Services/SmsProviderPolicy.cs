namespace FlowerShop.Infrastructure.Services;

public static class SmsProviderPolicy
{
    public static void EnsureAllowed(string provider, bool isDevelopment)
    {
        if (provider.Equals("mock", StringComparison.OrdinalIgnoreCase) && !isDevelopment)
            throw new InvalidOperationException("Mock SMS is only available in Development. Configure a real SMS provider before deployment.");
    }
}


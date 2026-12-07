namespace AiSupportAgent.Tests;

public class FakeEmbeddingService : IEmbeddingService
{
   public Task<float[]> GenerateEmbeddingAsync(string text)
    {
        if (text == "Authentication Failed")
            return Task.FromResult(new float[] { 1.0f, 0.0f, 0.0f });

        if (text == "Document A")
            return Task.FromResult(new float[] { 0.6f, 0.8f, 0.0f });

        if (text == "Document B")
            return Task.FromResult(new float[] { 1.0f, 0.0f, 0.0f });

        if (text == "Document C")
            return Task.FromResult(new float[] { 0.0f, 1.0f, 0.0f });

        if (text == "Wrong Dimensions")
            return Task.FromResult(new float[] { 1.0f, 0.0f });    

        if (text.Contains("Authentication Failed",
            StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(new float[] { 1.0f, 0.0f, 0.0f });

        if (text.Contains("Connection Timeout",
            StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(new float[] { 0.0f, 1.0f, 0.0f });

        if (text.Contains("Check your database username and password.",
            StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(new float[] { 1.0f, 0.0f, 0.0f });

        return Task.FromResult(new float[] { 0.0f, 0.0f, 1.0f });
    }
}

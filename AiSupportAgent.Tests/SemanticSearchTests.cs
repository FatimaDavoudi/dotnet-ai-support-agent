
using AiSupportAgent.Tests;
using RagCore;

public class SemanticSearchTests
{
    [Fact]
    public async Task SearchAsync_ShouldReturnIndexedDocument_WhenRelevantDocumentExists()
    {
        // Arrange
        var embeddingService = new FakeEmbeddingService();
        var semanticSearch = new SemanticSearch(embeddingService);

        var documents = new List<string>
        {
            "Check your database username and password."
        };

        await semanticSearch.IndexAsync(documents);

        // Act
        var results = await semanticSearch.SearchAsync(
            "Authentication Failed",
            relevanceThreshold: 0.5);

        // Assert
        Assert.Single(results);
        Assert.Equal(documents[0], results[0]);
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnEmptyList_WhenNoDocumentIsRelevant()
    {
        // Arrange
        var embeddingService = new FakeEmbeddingService();
        var semanticSearch = new SemanticSearch(embeddingService);

        await semanticSearch.IndexAsync(new List<string>
        {
            "Check your database username and password."
        });

        // Act
        var results = await semanticSearch.SearchAsync(
            "Connection Timeout",
            relevanceThreshold: 0.5);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnDocumentsInDescendingRelevanceOrder()
    {
        // Arrange
        var semanticSearch = new SemanticSearch(new FakeEmbeddingService());

        await semanticSearch.IndexAsync(new List<string>
        {
            "Document A",
            "Document C",
            "Document B"
        });

        // Act
        var results = await semanticSearch.SearchAsync(
            "Authentication Failed",
            relevanceThreshold: 0.5,
            topK: 3);

        // Assert
        Assert.Equal(
            new[] { "Document B", "Document A" },
            results);
    }

    [Fact]
    public async Task SearchAsync_ShouldThrowException_WhenQuestionIsEmpty()
    {
        // Arrange
        var semanticSearch = new SemanticSearch(new FakeEmbeddingService());

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => semanticSearch.SearchAsync(""));
    }

    [Fact]
    public async Task SearchAsync_ShouldThrowException_WhenThresholdIsInvalid()
    {
        // Arrange
        var semanticSearch = new SemanticSearch(new FakeEmbeddingService());

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => semanticSearch.SearchAsync(
                "Authentication Failed",
                relevanceThreshold: 1.5));
    }

    [Fact]
    public async Task ChunkingAndSearch_ShouldWorkTogether()
    {
        // Arrange
        var document = """
            Support Guide

            Authentication Failed

            Check your username and password.

            Connection Timeout

            Check the database server status.
            """;

        var chunking = new Chunking();
        var chunks = chunking.ChunkDocument(document);

        var semanticSearch = new SemanticSearch(
            new FakeEmbeddingService());

        // Act
        await semanticSearch.IndexAsync(chunks);

        var results = await semanticSearch.SearchAsync(
            "Authentication Failed",
            relevanceThreshold: 0.5,
            topK: 2);

        // Assert
        Assert.Equal(2, chunks.Count);
        Assert.Single(results);

        Assert.Contains("Authentication Failed", results[0]);
        Assert.DoesNotContain("Connection Timeout", results[0]);
    }

    [Fact]
    public async Task ChunkingAndSearch_ShouldReturnEmptyResults_WhenDocumentIsEmpty()
    {
        // Arrange
        var chunking = new Chunking();
        var chunks = chunking.ChunkDocument("");

        var semanticSearch = new SemanticSearch(
            new FakeEmbeddingService());

        // Act
        await semanticSearch.IndexAsync(chunks);

        var results = await semanticSearch.SearchAsync(
            "Authentication Failed",
            relevanceThreshold: 0.5);

        // Assert
        Assert.Empty(chunks);
        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_ShouldThrowException_WhenEmbeddingDimensionsDiffer()
    {
        // Arrange
        var semanticSearch = new SemanticSearch(
            new FakeEmbeddingService());

        await semanticSearch.IndexAsync(new List<string>
        {
            "Document A"
        });

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => semanticSearch.SearchAsync("Wrong Dimensions"));
    }

    [Fact]
    public async Task SearchWithScoresAsync_ShouldThrowException_WhenTopKIsInvalid()
    {
        var semanticSearch = new SemanticSearch(new FakeEmbeddingService());

        await Assert.ThrowsAsync<ArgumentException>(
            () => semanticSearch.SearchWithScoresAsync(
                "Authentication Failed", topK: 0));
    }

    [Fact]
    public async Task SearchWithScoresAsync_ShouldThrowException_WhenQuestionIsEmpty()
    {
        var semanticSearch = new SemanticSearch(new FakeEmbeddingService());

        await Assert.ThrowsAsync<ArgumentException>(
            () => semanticSearch.SearchWithScoresAsync(""));
    }

    [Fact]
    public async Task SearchWithScoresAsync_ShouldReturnDocumentsWithScoresInDescendingOrder()
    {
        // Arrange
        var semanticSearch = new SemanticSearch(new FakeEmbeddingService());

        await semanticSearch.IndexAsync(new List<string>
        {
            "Document A",
            "Document C",
            "Document B"
        });

        // Act
        var results = await semanticSearch.SearchWithScoresAsync(
            "Authentication Failed",
            topK: 3);

        // Assert
        Assert.Equal(3, results.Count);
        Assert.Equal("Document B", results[0].Chunk);
        Assert.Equal("Document A", results[1].Chunk);
        Assert.True(results[0].Score > results[1].Score);
    }

    [Fact]
    public async Task IndexAsync_ShouldReplacePreviousDocuments_WhenCalledAgain()
    {
        // Arrange
        var semanticSearch = new SemanticSearch(new FakeEmbeddingService());

        await semanticSearch.IndexAsync(new List<string>
        {
            "Document A"
        });

        // Act
        await semanticSearch.IndexAsync(new List<string>
        {
            "Document B"
        });

        var results = await semanticSearch.SearchWithScoresAsync(
            "Authentication Failed");

        // Assert
        Assert.Single(results);
        Assert.Equal("Document B", results[0].Chunk);
    }
    
}

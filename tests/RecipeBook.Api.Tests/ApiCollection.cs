namespace RecipeBook.Api.Tests;

/// <summary>One API for all the tests: each startup drops the shared test database.</summary>
[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<RecipeBookApiFactory>
{
    public const string Name = "Api";
}

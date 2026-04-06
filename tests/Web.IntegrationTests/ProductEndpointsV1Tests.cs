// -----------------------------------------------------------------------------------
// Filename: ProductEndpointsV1Tests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Categories.CreateCategory;
using NetCa.Modules.Catalog.Application.UseCases.Products.CreateProduct;
using NetCa.Web.Endpoints.Categories;

namespace NetCa.Web.IntegrationTests;

/// <summary>
/// Integration tests for V1 Product endpoints.
/// </summary>
[TestFixture]
public sealed class ProductEndpointsV1Tests
{
    private WebTestFixture App { get; set; } = new();

    /// <summary>
    /// Initializes the test fixture before any tests run.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        App = new WebTestFixture();
        await App.InitializeAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Disposes of the test fixture after all tests have run.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        await App.DisposeAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Tests that creating a product via V1 endpoint (using query param) returns Created with correct payload.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CreateProductV1_ShouldReturnCreated()
    {
        var (_, createdCat) = await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(
                new CreateCategoryCommand("Prod Cat V1", "Cat V1"))
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        var command = new CreateProductCommand("Prod V1", "Desc V1", 123.45m, catId);

        // Use the main endpoint but append ?api-version=1 to the request URL explicitly or rely on FastEndpoints query support
        // Since POSTAsync uses the endpoint type to determine the URL, we can't easily inject query params via the type-safe method without overriding.
        // So we use the generic RequestAsync or manual URL construction if needed,
        // BUT FastEndpoints test client allows adding query params.

        // Actually, easiest way is to use the Send method or manually construct the request if the client helper doesn't support query params easily on typed calls.
        // However, let's stick to the typed client and assume the logic inside handles it.
        // Wait, the typed client POSTAsync<TEndpoint> derives the URL from TEndpoint.Configure().
        // It won't append ?api-version=1.

        // We need to use the untyped request to append query param.
        var response = await App.Client.PostAsJsonAsync("/api/products?api-version=1", command).ConfigureAwait(false);
        var result = await response.Content.ReadFromJsonAsync<JsonApiDocument<JsonApiResource<ProductAttributes>>>().ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        result.ShouldNotBeNull();
        result.Data.Attributes.Name.ShouldBe(command.Name);
        result.Data.Attributes.Description.ShouldBe(command.Description);
        result.Data.Attributes.Price.ShouldBe(command.Price);
        result.Data.Attributes.CategoryId.ShouldBe(catId);
        Guid.Parse(result.Data.Id).ShouldNotBe(Guid.Empty);
    }
}

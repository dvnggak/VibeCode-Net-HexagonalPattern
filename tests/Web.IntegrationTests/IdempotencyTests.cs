// -----------------------------------------------------------------------------------
// Filename: IdempotencyTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Categories.CreateCategory;
using NetCa.Modules.Catalog.Application.UseCases.Products.CreateProduct;

namespace NetCa.Web.IntegrationTests;

/// <summary>
/// Integration tests for Idempotency feature covering Categories and Products.
/// </summary>
[TestFixture]
public sealed class IdempotencyTests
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

    #region Category Idempotency Tests

    /// <summary>
    /// Tests that two identical POST requests with the same idempotency key return the same response.
    /// The second request should return from cache.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CreateCategory_WithIdempotencyKey_ReturnsSameResponseForDuplicateRequest()
    {
        // Arrange
        var command = new CreateCategoryCommand($"Category {Guid.NewGuid()}", "Test Description");
        var idempotencyKey = Guid.NewGuid().ToString();

        // Act - First request with idempotency key
        var requestMessage1 = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/categories", UriKind.Relative));
        requestMessage1.Headers.Add("Idempotency-Key", idempotencyKey);
        requestMessage1.Content = JsonContent.Create(command);
        var response1 = await App.Client.SendAsync(requestMessage1).ConfigureAwait(false);
        var body1 = await response1.Content.ReadAsStringAsync().ConfigureAwait(false);

        // Act - Second request with same idempotency key (should return cached)
        var requestMessage2 = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/categories", UriKind.Relative));
        requestMessage2.Headers.Add("Idempotency-Key", idempotencyKey);
        requestMessage2.Content = JsonContent.Create(command);
        var response2 = await App.Client.SendAsync(requestMessage2).ConfigureAwait(false);
        var body2 = await response2.Content.ReadAsStringAsync().ConfigureAwait(false);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(response1.StatusCode, Is.EqualTo(HttpStatusCode.Created), $"First request should return 201 Created. Got: {response1.StatusCode}, Body: {body1}");
            Assert.That(response2.StatusCode, Is.EqualTo(HttpStatusCode.Created), $"Second request should return 201 Created (cached). Got: {response2.StatusCode}, Body: {body2}");
            Assert.That(body1, Is.Not.Empty, "First response body should not be empty.");
            Assert.That(body1, Is.EqualTo(body2), "Responses should be exactly the same (cached).");
        });
    }

    /// <summary>
    /// Tests that a request without idempotency key works normally.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CreateCategory_WithoutIdempotencyKey_ShouldWorkNormally()
    {
        // Arrange
        var command = new CreateCategoryCommand($"Category {Guid.NewGuid()}", "No Idempotency");

        // Act
        var requestMessage = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/categories", UriKind.Relative));
        requestMessage.Content = JsonContent.Create(command);
        var response = await App.Client.SendAsync(requestMessage).ConfigureAwait(false);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Request without idempotency key should still succeed.");
    }

    /// <summary>
    /// Tests that two different idempotency keys create two different resources.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CreateCategory_DifferentIdempotencyKeys_CreatesDifferentResources()
    {
        // Arrange
        var command1 = new CreateCategoryCommand($"Category {Guid.NewGuid()}", "Key 1");
        var command2 = new CreateCategoryCommand($"Category {Guid.NewGuid()}", "Key 2");

        // Act
        var req1 = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/categories", UriKind.Relative));
        req1.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        req1.Content = JsonContent.Create(command1);
        var response1 = await App.Client.SendAsync(req1).ConfigureAwait(false);

        var req2 = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/categories", UriKind.Relative));
        req2.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        req2.Content = JsonContent.Create(command2);
        var response2 = await App.Client.SendAsync(req2).ConfigureAwait(false);

        var body1 = await response1.Content.ReadAsStringAsync().ConfigureAwait(false);
        var body2 = await response2.Content.ReadAsStringAsync().ConfigureAwait(false);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(response1.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response2.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(body1, Is.Not.EqualTo(body2), "Different keys should produce different resources.");
        });
    }

    #endregion

    #region Product Idempotency Tests

    /// <summary>
    /// Tests that two identical POST requests for product creation with the same idempotency key
    /// return the same cached response.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CreateProduct_WithIdempotencyKey_ReturnsSameResponseForDuplicateRequest()
    {
        // Arrange - Create a category first
        var catCommand = new CreateCategoryCommand($"ProdIdem Cat {Guid.NewGuid()}", "For Product Idempotency");
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand,
                JsonApiDocument<JsonApiResource<CategoryAttributes>>>(catCommand)
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        var productCommand = new CreateProductCommand($"Product {Guid.NewGuid()}", "Idempotent Product", 99.99m, catId);
        var idempotencyKey = Guid.NewGuid().ToString();

        // Act - First request
        var req1 = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/products", UriKind.Relative));
        req1.Headers.Add("Idempotency-Key", idempotencyKey);
        req1.Content = JsonContent.Create(productCommand);
        var response1 = await App.Client.SendAsync(req1).ConfigureAwait(false);
        var body1 = await response1.Content.ReadAsStringAsync().ConfigureAwait(false);

        // Act - Second request with same key (should return cached)
        var req2 = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/products", UriKind.Relative));
        req2.Headers.Add("Idempotency-Key", idempotencyKey);
        req2.Content = JsonContent.Create(productCommand);
        var response2 = await App.Client.SendAsync(req2).ConfigureAwait(false);
        var body2 = await response2.Content.ReadAsStringAsync().ConfigureAwait(false);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(response1.StatusCode, Is.EqualTo(HttpStatusCode.Created), $"First product request should return 201 Created. Got: {response1.StatusCode}, Body: {body1}");
            Assert.That(response2.StatusCode, Is.EqualTo(HttpStatusCode.Created), $"Second product request should return 201 Created (cached). Got: {response2.StatusCode}, Body: {body2}");
            Assert.That(body1, Is.Not.Empty, "First product response body should not be empty.");
            Assert.That(body1, Is.EqualTo(body2), "Product responses should be exactly the same (cached).");
        });
    }

    /// <summary>
    /// Tests that a product creation request without idempotency key works normally.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CreateProduct_WithoutIdempotencyKey_ShouldWorkNormally()
    {
        // Arrange - Create a category first
        var catCommand = new CreateCategoryCommand($"ProdNoIdem Cat {Guid.NewGuid()}", "For Product No Idempotency");
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand,
                JsonApiDocument<JsonApiResource<CategoryAttributes>>>(catCommand)
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        var productCommand = new CreateProductCommand($"Product {Guid.NewGuid()}", "No Key Product", 50.00m, catId);

        // Act
        var req = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/products", UriKind.Relative));
        req.Content = JsonContent.Create(productCommand);
        var response = await App.Client.SendAsync(req).ConfigureAwait(false);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Product request without idempotency key should succeed.");
    }

    /// <summary>
    /// Tests that two different idempotency keys create two different products.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CreateProduct_DifferentIdempotencyKeys_CreatesDifferentResources()
    {
        // Arrange - Create a category first
        var catCommand = new CreateCategoryCommand($"ProdDiffKey Cat {Guid.NewGuid()}", "For Product Different Keys");
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand,
                JsonApiDocument<JsonApiResource<CategoryAttributes>>>(catCommand)
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        var cmd1 = new CreateProductCommand($"Product {Guid.NewGuid()}", "Product Key 1", 10m, catId);
        var cmd2 = new CreateProductCommand($"Product {Guid.NewGuid()}", "Product Key 2", 20m, catId);

        // Act
        var req1 = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/products", UriKind.Relative));
        req1.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        req1.Content = JsonContent.Create(cmd1);
        var response1 = await App.Client.SendAsync(req1).ConfigureAwait(false);

        var req2 = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/products", UriKind.Relative));
        req2.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        req2.Content = JsonContent.Create(cmd2);
        var response2 = await App.Client.SendAsync(req2).ConfigureAwait(false);

        var body1 = await response1.Content.ReadAsStringAsync().ConfigureAwait(false);
        var body2 = await response2.Content.ReadAsStringAsync().ConfigureAwait(false);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(response1.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response2.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(body1, Is.Not.EqualTo(body2), "Different keys should produce different products.");
        });
    }

    #endregion
}

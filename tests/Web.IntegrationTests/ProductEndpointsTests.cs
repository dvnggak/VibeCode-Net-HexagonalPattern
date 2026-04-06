// -----------------------------------------------------------------------------------
// Filename: ProductEndpointsTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Categories.CreateCategory;
using NetCa.Modules.Catalog.Application.UseCases.Products.CreateProduct;
using NetCa.Modules.Catalog.Application.UseCases.Products.GetProduct;
using NetCa.Modules.Catalog.Application.UseCases.Products.GetProducts;
using NetCa.Modules.Catalog.Application.UseCases.Products.PatchProduct;
using NetCa.Modules.Catalog.Application.UseCases.Products.UpdateProduct;
using NetCa.Web.Endpoints.Categories;
using NetCa.Web.Endpoints.Products;

namespace NetCa.Web.IntegrationTests;

/// <summary>
/// Integration tests for Product endpoints.
/// </summary>
[TestFixture]
public sealed class ProductEndpointsTests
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
    /// Tests that creating a product returns Created and correct JSON:API document.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(1)]
    public async Task CreateProduct_ShouldReturnCreated()
    {
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("Prod Cat", "Cat"))
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        var command = new CreateProductCommand("Prod 1", "Desc", 123.45m, catId);

        var (response, result) = await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(command)
            .ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        result.ShouldNotBeNull();
        result.Data.Attributes.Name.ShouldBe(command.Name);
        result.Data.Attributes.Description.ShouldBe(command.Description);
        result.Data.Attributes.Price.ShouldBe(command.Price);
        Guid.Parse(result.Data.Id).ShouldNotBe(Guid.Empty);
        result.Data.Attributes.CategoryId.ShouldBe(catId);
    }

    /// <summary>
    /// Tests that getting a product returns the product with expected attributes.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(2)]
    public async Task GetProduct_ShouldReturnProduct()
    {
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("Get Prod Cat", "Cat"))
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        var (_, createdProd) = await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("Get Prod", "Desc", 10m, catId))
            .ConfigureAwait(false);

        var createdId = Guid.Parse(createdProd.Data.Id);
        var (response, result) = await App.Client
            .GETAsync<Endpoints.Products.Get, GetProductQuery, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new GetProductQuery(createdId))
            .ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.ShouldNotBeNull();
        Guid.Parse(result.Data.Id).ShouldBe(createdId);
        result.Data.Attributes.CategoryId.ShouldBe(catId);
    }

    /// <summary>
    /// Tests that updating a product returns OK and updates fields.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(3)]
    public async Task UpdateProduct_ShouldUpdateAndReturnOk()
    {
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("Upd Prod Cat", "Cat"))
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        var (_, createdProd) = await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("Upd Prod", "Desc", 50m, catId))
            .ConfigureAwait(false);
        var createdId = Guid.Parse(createdProd.Data.Id);

        var updateCmd = new UpdateProductCommand(createdId, "Updated Prod", "New Desc", 99.99m, catId);
        var (response, result) = await App.Client
            .PUTAsync<Endpoints.Products.Update, UpdateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(updateCmd)
            .ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.Data.Attributes.Name.ShouldBe("Updated Prod");
        result.Data.Attributes.Description.ShouldBe("New Desc");
        result.Data.Attributes.Price.ShouldBe(99.99m);
        result.Data.Attributes.CategoryId.ShouldBe(catId);
    }

    /// <summary>
    /// Tests that deleting a product returns NoContent and subsequent get is NotFound.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(4)]
    public async Task DeleteProduct_ShouldReturnNoContent()
    {
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("Del Prod Cat", "Cat"))
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        var (_, createdProd) = await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("Del Prod", "Desc", 20m, catId))
            .ConfigureAwait(false);
        var createdId = Guid.Parse(createdProd.Data.Id);

        var response = await App.Client.DELETEAsync<Endpoints.Products.Delete, DeleteProductRequest>(new DeleteProductRequest(createdId)).ConfigureAwait(false);
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var (getResponse, _) = await App.Client
            .GETAsync<Endpoints.Products.Get, GetProductQuery, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new GetProductQuery(createdId))
            .ConfigureAwait(false);
        getResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    /// <summary>
    /// Tests that listing products returns a paged result with at least two items.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(5)]
    public async Task ListProducts_ShouldReturnPagedResult()
    {
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("List Prod Cat", "Cat"))
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("List P1", "D1", 1m, catId))
            .ConfigureAwait(false);
        await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("List P2", "D2", 2m, catId))
            .ConfigureAwait(false);

        var query = new GetProductsQuery(null, null);
        var (response, result) = await App.Client
            .GETAsync<Endpoints.Products.Gets, GetProductsQuery, JsonApiDocument<List<JsonApiResource<ProductAttributes>>>>(query)
            .ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.Data.Count.ShouldBeGreaterThanOrEqualTo(2);
    }

    /// <summary>
    /// Verifies PATCH updates partial fields (name, price) and returns OK.
    /// </summary>
    /// <returns>A Task representing the asynchronous test execution.</returns>
    [Test]
    [Order(6)]
    public async Task PatchProduct_ShouldUpdatePartialFields()
    {
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("Patch Prod Cat", "Cat"))
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        var (_, createdProd) = await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("Patch Prod", "Desc", 10m, catId))
            .ConfigureAwait(false);
        var id = Guid.Parse(createdProd.Data.Id);

        var patch = new PatchProductCommand(id, Name: "Patched Name", Price: 777m);
        using var req = new HttpRequestMessage(HttpMethod.Patch, new Uri($"/api/products/{id}", UriKind.Relative));
        req.Content = JsonContent.Create(patch);
        var response = await App.Client.SendAsync(req).ConfigureAwait(false);
        var result = await response.Content.ReadFromJsonAsync<JsonApiDocument<JsonApiResource<ProductAttributes>>>().ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        result!.Data.Attributes.Name.ShouldBe("Patched Name");
        result.Data.Attributes.Price.ShouldBe(777m);
        result.Data.Attributes.CategoryId.ShouldBe(catId);
    }

    /// <summary>
    /// Verifies ascending sorting by name on product list filtered by category.
    /// </summary>
    /// <returns>A Task representing the asynchronous test execution.</returns>
    [Test]
    [Order(7)]
    public async Task ListProducts_Sorting_ByNameAsc_ShouldBeOrdered()
    {
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("Sort Prod Cat", "Cat"))
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("B Item", "D", 10m, catId))
            .ConfigureAwait(false);
        await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("A Item", "D", 20m, catId))
            .ConfigureAwait(false);
        await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("C Item", "D", 30m, catId))
            .ConfigureAwait(false);

        var query = new GetProductsQuery(null, Sorts: "name", CategoryId: catId);
        var (response, result) = await App.Client
            .GETAsync<Endpoints.Products.Gets, GetProductsQuery, JsonApiDocument<List<JsonApiResource<ProductAttributes>>>>(query)
            .ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var names = result.Data.Select(d => d.Attributes.Name).ToList();
        names.ShouldBe(["A Item", "B Item", "C Item"], true);
    }

    /// <summary>
    /// Verifies product paging with page=2 and size=2 within a specific category.
    /// </summary>
    /// <returns>A Task representing the asynchronous test execution.</returns>
    [Test]
    [Order(8)]
    public async Task ListProducts_Paging_Page2_Size2_FilteredByCategory()
    {
        var (_, createdCat) = await App.Client
            .POSTAsync<Endpoints.Categories.Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("Page Prod Cat", "Cat"))
            .ConfigureAwait(false);
        var catId = Guid.Parse(createdCat.Data.Id);

        await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("P1", "D", 1m, catId))
            .ConfigureAwait(false);
        await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("P2", "D", 2m, catId))
            .ConfigureAwait(false);
        await App.Client
            .POSTAsync<Endpoints.Products.Create, CreateProductCommand, JsonApiDocument<JsonApiResource<ProductAttributes>>>(new CreateProductCommand("P3", "D", 3m, catId))
            .ConfigureAwait(false);

        var query = new GetProductsQuery(null, Sorts: "name", PageNumber: 2, PageSize: 2, CategoryId: catId);
        var (response, result) = await App.Client
            .GETAsync<Endpoints.Products.Gets, GetProductsQuery, JsonApiDocument<List<JsonApiResource<ProductAttributes>>>>(query)
            .ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.Data.Count.ShouldBe(1);
        result.Data[0].Attributes.Name.ShouldBe("P3");
    }
}

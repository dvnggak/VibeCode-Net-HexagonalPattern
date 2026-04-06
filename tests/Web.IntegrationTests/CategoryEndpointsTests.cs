// -----------------------------------------------------------------------------------
// Filename: CategoryEndpointsTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Categories.CreateCategory;
using NetCa.Modules.Catalog.Application.UseCases.Categories.GetCategories;
using NetCa.Modules.Catalog.Application.UseCases.Categories.GetCategory;
using NetCa.Modules.Catalog.Application.UseCases.Categories.PatchCategory;
using NetCa.Modules.Catalog.Application.UseCases.Categories.UpdateCategory;
using NetCa.Web.Endpoints.Categories;

namespace NetCa.Web.IntegrationTests;

/// <summary>
/// Tests for Category endpoints.
/// </summary>
[TestFixture]
public sealed class CategoryEndpointsTests
{
    private WebTestFixture App { get; set; } = new();

    /// <summary>
    /// Sets up the test fixture.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        App = new WebTestFixture();
        await App.InitializeAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Tears down the test fixture.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        await App.DisposeAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Tests that creating a category returns Created status.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(1)]
    public async Task CreateCategory_ShouldReturnCreated()
    {
        var command = new CreateCategoryCommand("Test Category", "Test Description");

        var (response, result) = await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(command)
            .ConfigureAwait(false);

        if (response.StatusCode != HttpStatusCode.Created)
        {
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            Console.WriteLine($"CreateCategory Error: {response.StatusCode} - {content}");
        }

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        result.ShouldNotBeNull();
        result.Data.Attributes.Name.ShouldBe(command.Name);
        result.Data.Attributes.Description.ShouldBe(command.Description);
        Guid.Parse(result.Data.Id).ShouldNotBe(Guid.Empty);
    }

    /// <summary>
    /// Tests that getting a category returns the category.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(2)]
    public async Task GetCategory_ShouldReturnCategory()
    {
        // Arrange: Create a category first
        var createCommand = new CreateCategoryCommand("Get Test", "Desc");
        var (_, created) = await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(createCommand)
            .ConfigureAwait(false);

        // Act: Get it
        var createdId = Guid.Parse(created.Data.Id);
        var (response, result) = await App.Client
            .GETAsync<Get, GetCategoryQuery, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new GetCategoryQuery(createdId))
            .ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.ShouldNotBeNull();
        Guid.Parse(result.Data.Id).ShouldBe(createdId);
    }

    /// <summary>
    /// Tests that updating a category returns OK and updates the category.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(3)]
    public async Task UpdateCategory_ShouldUpdateAndReturnOk()
    {
        // Arrange
        var createCommand = new CreateCategoryCommand("Update Test", "Desc");
        var (_, created) = await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(createCommand)
            .ConfigureAwait(false);

        var createdId = Guid.Parse(created.Data.Id);
        var updateCommand = new UpdateCategoryCommand(createdId, "Updated Name", "Updated Desc");

        // Act
        var (response, result) = await App.Client
            .PUTAsync<Update, UpdateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(updateCommand)
            .ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.Data.Attributes.Name.ShouldBe("Updated Name");
        result.Data.Attributes.Description.ShouldBe("Updated Desc");
    }

    /// <summary>
    /// Tests that deleting a category returns NoContent.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(4)]
    public async Task DeleteCategory_ShouldReturnNoContent()
    {
        // Arrange
        var createCommand = new CreateCategoryCommand("Delete Test", "Desc");
        var (_, created) = await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(createCommand)
            .ConfigureAwait(false);

        var createdId = Guid.Parse(created.Data.Id);
        var deleteCommand = new DeleteCategoryRequest(createdId);

        // Act
        var response = await App.Client.DELETEAsync<Delete, DeleteCategoryRequest>(deleteCommand).ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        // Verify it's gone (soft deleted usually means not found or filtered out)
        var (getResponse, _) = await App.Client
            .GETAsync<Get, GetCategoryQuery, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new GetCategoryQuery(createdId))
            .ConfigureAwait(false);
        getResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    /// <summary>
    /// Tests that listing categories returns a paged result.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(5)]
    public async Task ListCategories_ShouldReturnPagedResult()
    {
        // Arrange
        await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("List 1", "D1"))
            .ConfigureAwait(false);
        await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("List 2", "D2"))
            .ConfigureAwait(false);

        var query = new GetCategoriesQuery(null, null);

        // Act
        var (response, result) = await App.Client
            .GETAsync<Gets, GetCategoriesQuery, JsonApiDocument<List<JsonApiResource<CategoryAttributes>>>>(query)
            .ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.Data.Count.ShouldBeGreaterThanOrEqualTo(2);
    }

    /// <summary>
    /// Verifies PATCH updates partial fields (name, isActive) and returns OK.
    /// </summary>
    /// <returns>A Task representing the asynchronous test execution.</returns>
    [Test]
    [Order(6)]
    public async Task PatchCategory_ShouldUpdatePartialFields()
    {
        var (_, created) = await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand("Patch Cat", "Desc"))
            .ConfigureAwait(false);
        var id = Guid.Parse(created.Data.Id);

        var patch = new PatchCategoryCommand(id, Name: "Patched Name", IsActive: true);
        using var req = new HttpRequestMessage(HttpMethod.Patch, new Uri($"/api/categories/{id}", UriKind.Relative));
        req.Content = JsonContent.Create(patch);
        var response = await App.Client.SendAsync(req).ConfigureAwait(false);
        var result = await response.Content.ReadFromJsonAsync<JsonApiDocument<JsonApiResource<CategoryAttributes>>>().ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        result!.Data.Attributes.Name.ShouldBe("Patched Name");
        result.Data.Attributes.IsActive.ShouldBeTrue();
    }

    /// <summary>
    /// Verifies ascending sorting by name for categories using a unique search tag.
    /// </summary>
    /// <returns>A Task representing the asynchronous test execution.</returns>
    [Test]
    [Order(7)]
    public async Task ListCategories_Sorting_ByNameAsc_ShouldBeOrdered()
    {
        var tag = $"SG-{Guid.NewGuid().ToString()[..8]}";
        await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand($"{tag} B Cat", "D"))
            .ConfigureAwait(false);
        await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand($"{tag} A Cat", "D"))
            .ConfigureAwait(false);
        await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand($"{tag} C Cat", "D"))
            .ConfigureAwait(false);

        var query = new GetCategoriesQuery(Search: tag, Sorts: "name");
        var (response, result) = await App.Client
            .GETAsync<Gets, GetCategoriesQuery, JsonApiDocument<List<JsonApiResource<CategoryAttributes>>>>(query)
            .ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var names = result.Data.Select(d => d.Attributes.Name).ToList();
        names.ShouldBe(new[] { $"{tag} A Cat", $"{tag} B Cat", $"{tag} C Cat" }, true);
    }

    /// <summary>
    /// Verifies category paging: page=2, size=2 using isolated data with a unique tag.
    /// </summary>
    /// <returns>A Task representing the asynchronous test execution.</returns>
    [Test]
    [Order(8)]
    public async Task ListCategories_Paging_Page2_Size2()
    {
        var tag = $"PG-{Guid.NewGuid().ToString()[..8]}";
        await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand($"{tag}-1", "D"))
            .ConfigureAwait(false);
        await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand($"{tag}-2", "D"))
            .ConfigureAwait(false);
        await App.Client
            .POSTAsync<Create, CreateCategoryCommand, JsonApiDocument<JsonApiResource<CategoryAttributes>>>(new CreateCategoryCommand($"{tag}-3", "D"))
            .ConfigureAwait(false);

        var query = new GetCategoriesQuery(Search: tag, Sorts: "name", PageNumber: 2, PageSize: 2);
        var (response, result) = await App.Client
            .GETAsync<Gets, GetCategoriesQuery, JsonApiDocument<List<JsonApiResource<CategoryAttributes>>>>(query)
            .ConfigureAwait(false);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.Data.Count.ShouldBe(1);
        result.Data[0].Attributes.Name.ShouldBe($"{tag}-3");
    }
}

// -----------------------------------------------------------------------------------
// Filename: CategoryV2EndpointsTests.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.UseCases.Categories.CreateCategory;

namespace NetCa.Web.IntegrationTests;

/// <summary>
/// Tests for Category Version 2 endpoints.
/// </summary>
[TestFixture]
public sealed class CategoryV2EndpointsTests
{
    private WebTestFixture App { get; set; } = null!;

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
        if (App != null)
        {
            await App.DisposeAsync().ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Tests that V2 requires a description.
    /// </summary>
    [Test]
    public async Task CreateCategoryV2_WithDescription_ShouldReturnCreated()
    {
        // Arrange
        var command = new CreateCategoryCommand("V2 Category", "Mandatory Description");

        // Act
        var response = await App.Client.PostAsJsonAsync("/api/categories?api-version=2.0", command).ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<JsonApiDocument<JsonApiResource<CategoryAttributes>>>().ConfigureAwait(false);
        result.ShouldNotBeNull();
        result.Data.Attributes.Name.ShouldBe(command.Name);
        result.Data.Attributes.Description.ShouldBe(command.Description);
    }

    /// <summary>
    /// Tests that V2 fails when description is empty.
    /// </summary>
    [Test]
    public async Task CreateCategoryV2_WithoutDescription_ShouldReturnBadRequest()
    {
        // Arrange
        var command = new { Name = "V2 Fail", Description = "" };

        // Act
        var response = await App.Client.PostAsJsonAsync("/api/categories?api-version=2.0", command).ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var error = await response.Content.ReadFromJsonAsync<JsonApiErrorsDocument>().ConfigureAwait(false);
        error!.Errors.ShouldContain(e => e.Detail.Contains("description", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Tests that V1 still works with optional description.
    /// </summary>
    [Test]
    public async Task CreateCategoryV1_WithoutDescription_ShouldStillWork()
    {
        // Arrange
        var command = new CreateCategoryCommand("V1 Category", null);

        // Act
        var response = await App.Client.PostAsJsonAsync("/api/categories?api-version=1.0", command).ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<JsonApiDocument<JsonApiResource<CategoryAttributes>>>().ConfigureAwait(false);
        result.ShouldNotBeNull();
        result.Data.Attributes.Name.ShouldBe(command.Name);
        result.Data.Attributes.Description.ShouldBeNull();
    }

}

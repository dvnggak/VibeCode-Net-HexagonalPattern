// -----------------------------------------------------------------------------------
// Filename: DevelopmentEndpointsTests.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models.Messaging;
using NetCa.Web.Endpoints.Development.Messaging;
using NetCa.Web.Infrastructure.Extensions;
using NetCa.Web.IntegrationTests.Fakes;

namespace NetCa.Web.IntegrationTests;

/// <summary>
/// Integration tests for Development endpoints.
/// </summary>
[TestFixture]
public sealed class DevelopmentEndpointsTests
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
    /// Tests that the endpoint list returns OK with JsonApi format in non-production environment.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(1)]
    public async Task GetEndpointList_ShouldReturnOkWithJsonApiFormat()
    {
        // Act
        var response = await App.Client
            .GetAsync(new Uri("/api/development/endpoint", UriKind.Relative))
            .ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var contentType = response.Content.Headers.ContentType?.MediaType;
        contentType.ShouldBe("application/vnd.api+json");

        var result = await response.Content
            .ReadFromJsonAsync<JsonApiDocument<List<EndpointListDto>>>()
            .ConfigureAwait(false);

        result.ShouldNotBeNull();
        result.Jsonapi.ShouldNotBeNull();
        result.Jsonapi.Version.ShouldBe("1.1");
        result.Data.ShouldNotBeNull();
        result.Data.Count.ShouldBeGreaterThan(0);
    }

    /// <summary>
    /// Tests that the endpoint list contains expected endpoints with populated Url and Method.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(2)]
    public async Task GetEndpointList_ShouldContainExpectedEndpoints()
    {
        // Act
        var response = await App.Client
            .GetAsync(new Uri("/api/development/endpoint", UriKind.Relative))
            .ConfigureAwait(false);
        var result = await response.Content
            .ReadFromJsonAsync<JsonApiDocument<List<EndpointListDto>>>()
            .ConfigureAwait(false);

        // Assert
        result.ShouldNotBeNull();
        var endpoints = result.Data;

        // Verify categories endpoints are present
        var categoriesEndpoints = endpoints.Where(e => e.Controller == "Categories").ToList();
        categoriesEndpoints.Count.ShouldBeGreaterThan(0);

        // Verify products endpoints are present
        var productsEndpoints = endpoints.Where(e => e.Controller == "Products").ToList();
        productsEndpoints.Count.ShouldBeGreaterThan(0);

        // Verify all endpoints have a non-empty Url
        endpoints.ShouldAllBe(e => !string.IsNullOrEmpty(e.Url), "All endpoints should have a URL.");

        // Verify all endpoints have a non-empty Method
        endpoints.ShouldAllBe(e => !string.IsNullOrEmpty(e.Method), "All endpoints should have an HTTP Method.");
    }

    /// <summary>
    /// Tests that the endpoint list populates Group and RoleLevel from attributes.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(3)]
    public async Task GetEndpointList_ShouldPopulateGroupAndRoleLevel()
    {
        // Act
        var response = await App.Client
            .GetAsync(new Uri("/api/development/endpoint", UriKind.Relative))
            .ConfigureAwait(false);
        var result = await response.Content
            .ReadFromJsonAsync<JsonApiDocument<List<EndpointListDto>>>()
            .ConfigureAwait(false);

        // Assert
        result.ShouldNotBeNull();

        // List has both Group and RoleLevel attributes
        var listCategories = result.Data.FirstOrDefault(e =>
            e.Controller == "Categories" && e.Action == "Get");
        listCategories.ShouldNotBeNull();
        listCategories.Groups.ShouldNotBeEmpty();
        listCategories.RoleLevel.ShouldNotBeEmpty();
    }

    /// <summary>
    /// Tests that the endpoint list excludes development endpoints.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(4)]
    public async Task GetEndpointList_ShouldExcludeDevelopmentEndpoints()
    {
        // Act
        var response = await App.Client
            .GetAsync(new Uri("/api/development/endpoint", UriKind.Relative))
            .ConfigureAwait(false);
        var result = await response.Content
            .ReadFromJsonAsync<JsonApiDocument<List<EndpointListDto>>>()
            .ConfigureAwait(false);

        // Assert
        result.ShouldNotBeNull();

        // No Development endpoints should appear in the list
        var devEndpoints = result.Data.Where(e => e.Controller == "Development").ToList();
        devEndpoints.Count.ShouldBe(0);
    }

    /// <summary>
    /// Tests that each endpoint has a unique stable Id.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(5)]
    public async Task GetEndpointList_ShouldHaveUniqueIds()
    {
        // Act
        var response = await App.Client
            .GetAsync(new Uri("/api/development/endpoint", UriKind.Relative))
            .ConfigureAwait(false);
        var result = await response.Content
            .ReadFromJsonAsync<JsonApiDocument<List<EndpointListDto>>>()
            .ConfigureAwait(false);

        // Assert
        result.ShouldNotBeNull();
        var ids = result.Data.Select(e => e.Id).ToList();
        ids.Distinct().Count().ShouldBe(ids.Count, "All endpoint IDs should be unique.");
        ids.ShouldAllBe(id => id != Guid.Empty, "No endpoint ID should be an empty GUID.");
    }

    /// <summary>
    /// Tests that the endpoint list contains the correct HTTP methods for known endpoints.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(6)]
    public async Task GetEndpointList_ShouldHaveCorrectHttpMethods()
    {
        // Act
        var response = await App.Client
            .GetAsync(new Uri("/api/development/endpoint", UriKind.Relative))
            .ConfigureAwait(false);
        var result = await response.Content
            .ReadFromJsonAsync<JsonApiDocument<List<EndpointListDto>>>()
            .ConfigureAwait(false);

        // Assert
        result.ShouldNotBeNull();

        // Create should be POST
        var createCat = result.Data.FirstOrDefault(e =>
            e.Controller == "Categories" && e.Action == "Create");
        createCat.ShouldNotBeNull();
        createCat.Method.ShouldBe("POST");

        // List should be GET
        var listCat = result.Data.FirstOrDefault(e =>
            e.Controller == "Categories" && e.Action == "Get");
        listCat.ShouldNotBeNull();
        listCat.Method.ShouldBe("GET");
    }

    /// <summary>
    /// Tests that the endpoint list is sorted by Controller then Action.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Order(7)]
    public async Task GetEndpointList_ShouldBeSortedByControllerThenAction()
    {
        // Act
        var response = await App.Client
            .GetAsync(new Uri("/api/development/endpoint", UriKind.Relative))
            .ConfigureAwait(false);
        var result = await response.Content
            .ReadFromJsonAsync<JsonApiDocument<List<EndpointListDto>>>()
            .ConfigureAwait(false);

        // Assert
        result.ShouldNotBeNull();
        var data = result.Data;

        var sorted = data
            .OrderBy(x => x.Controller)
            .ThenBy(x => x.Action)
            .ToList();

        data.ShouldBe(sorted);
    }

    /// <summary>
    /// Tests that the publish event endpoint returns OK and actually publishes to the message bus.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PublishEvent_ShouldReturnOk_AndPublishToMessageBus()
    {
        // Arrange
        var request = new PublishEventRequest
        {
            EventType = "IntegrationTestEvent",
            Payload = new { Message = "Integration Test" },
            ConnectionName = "TestConnection"
        };

        var fakePublisher = (FakeMessagePublisher)App.Services.GetRequiredService<IMessagePublisher>();

        // Act
        var response = await App.Client
            .PostAsJsonAsync("/api/development/messaging/publish", request)
            .ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PublishEventTestResponse>().ConfigureAwait(false);
        result!.Status.ShouldBe("Published");

        // Verify it reached the fake publisher
        var publishedMessage = fakePublisher.PublishedMessages
            .OfType<CloudEvent<object>>()
            .FirstOrDefault(m => m.Type == "IntegrationTestEvent");

        publishedMessage.ShouldNotBeNull();
    }

    /// <summary>
    /// Tests the round-trip messaging using fakes.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task MessagingRoundTrip_ShouldWork()
    {
        // Arrange
        const string connectionName = "RoundTripConnection";
        var fakeSubscriber = (FakeMessageSubscriber)App.Services.GetRequiredService<IMessageSubscriber>();
        var receivedEvents = new List<CloudEvent<string>>();

        await fakeSubscriber.SubscribeAsync<string>(connectionName, (cloudEvent, _) =>
        {
            receivedEvents.Add(cloudEvent);
            return Task.CompletedTask;
        }).ConfigureAwait(false);

        var testEvent = new CloudEvent<string>
        {
            Type = "TestType",
            Data = "Hello Roundtrip",
            Source = "Test"
        };

        // Act
        await fakeSubscriber.SimulateMessageAsync(connectionName, testEvent).ConfigureAwait(false);

        // Assert
        receivedEvents.Count.ShouldBe(1);
        receivedEvents[0].Data.ShouldBe("Hello Roundtrip");
    }

    private sealed record PublishEventTestResponse(string Status, string EventId);
}

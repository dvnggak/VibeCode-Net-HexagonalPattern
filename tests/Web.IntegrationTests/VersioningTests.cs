// -----------------------------------------------------------------------------------
// Filename: VersioningTests.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Web.IntegrationTests;

/// <summary>
///  Versioning tests.
/// </summary>
[TestFixture]
public sealed class VersioningTests
{
    private WebTestFixture App { get; set; } = new();

    /// <summary>
    ///  Initializes the test fixture before any tests run.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        App = new WebTestFixture();
        await App.InitializeAsync().ConfigureAwait(false);
    }

    /// <summary>
    ///  Disposes of the test fixture after all tests have run.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        await App.DisposeAsync().ConfigureAwait(false);
    }

    /// <summary>
    ///  Tests that the API returns an OK response when no version is provided in the request.
    ///  It should default to 1.0.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task Should_Return_Ok_When_No_Version_Provided()
    {
        // Act
        var response = await App.Client.GetAsync(new Uri("/api/products", UriKind.Relative)).ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.TryGetValues("api-supported-versions", out var supportedNoVer).ShouldBeTrue();
        var supportedNoVerStr = supportedNoVer!.FirstOrDefault() ?? string.Empty;
        supportedNoVerStr.ShouldContain("0");
        supportedNoVerStr.ShouldContain("1.0");
        response.Headers.TryGetValues("api-deprecated-versions", out var deprecatedNoVer).ShouldBeTrue();
        var deprecatedNoVerStr = deprecatedNoVer!.FirstOrDefault() ?? string.Empty;
        deprecatedNoVerStr.ShouldContain("0");
    }

    /// <summary>
    ///  Tests that the API returns an OK response when version 1.0 is provided in the request.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task Should_Return_Ok_When_Version_1_0_Provided()
    {
        // Act
        var response = await App.Client.GetAsync(new Uri("/api/products?api-version=1.0", UriKind.Relative)).ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.TryGetValues("api-supported-versions", out var supported).ShouldBeTrue();
        var supportedStr = supported!.FirstOrDefault() ?? string.Empty;
        supportedStr.ShouldContain("1.0");
        response.Headers.TryGetValues("api-deprecated-versions", out var deprecatedHeader1).ShouldBeTrue();
        var deprecatedHeader1Str = deprecatedHeader1!.FirstOrDefault() ?? string.Empty;
        deprecatedHeader1Str.ShouldContain("0");
    }

    /// <summary>
    ///  Tests that the API returns a Bad Request response when an invalid version is provided in the request.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task Should_Return_BadRequest_When_Invalid_Version_Provided()
    {
        // Act
        var response = await App.Client.GetAsync(new Uri("/api/products?api-version=99.0", UriKind.Relative)).ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Headers.TryGetValues("api-supported-versions", out var supportedBad).ShouldBeTrue();
        var supportedBadStr = supportedBad!.FirstOrDefault() ?? string.Empty;
        supportedBadStr.ShouldContain("1.0");
        response.Headers.TryGetValues("api-deprecated-versions", out var deprecatedHeader2).ShouldBeTrue();
        var deprecatedHeader2Str = deprecatedHeader2!.FirstOrDefault() ?? string.Empty;
        deprecatedHeader2Str.ShouldContain("0");
    }

    /// <summary>
    ///  Tests that the API returns OK when deprecated version 0 is provided and includes deprecated header.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task Should_Return_Ok_When_Deprecated_Version_0_Provided()
    {
        // Act
        var response = await App.Client.GetAsync(new Uri("/api/products?api-version=0", UriKind.Relative)).ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.TryGetValues("api-supported-versions", out var supported0).ShouldBeTrue();
        var supported0Str = supported0!.FirstOrDefault() ?? string.Empty;
        supported0Str.ShouldContain("0");
        supported0Str.ShouldContain("1.0");
        response.Headers.TryGetValues("api-deprecated-versions", out var deprecated).ShouldBeTrue();
        var deprecatedStr = deprecated!.FirstOrDefault() ?? string.Empty;
        deprecatedStr.ShouldContain("0");
    }

    /// <summary>
    ///  Tests that the API returns BadRequest when unsupported version 3 is provided.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task Should_Return_BadRequest_When_Version_3_Provided()
    {
        // Act
        var response = await App.Client.GetAsync(new Uri("/api/products?api-version=3", UriKind.Relative)).ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Headers.TryGetValues("api-supported-versions", out var supported3).ShouldBeTrue();
        var supported3Str = supported3!.FirstOrDefault() ?? string.Empty;
        supported3Str.ShouldContain("0");
        supported3Str.ShouldContain("1.0");
        response.Headers.TryGetValues("api-deprecated-versions", out var deprecated3).ShouldBeTrue();
        var deprecated3Str = deprecated3!.FirstOrDefault() ?? string.Empty;
        deprecated3Str.ShouldContain("0");
    }

    /// <summary>
    ///  Tests that the API returns OK when version 1.0 is provided via the alias "version".
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task Should_Return_Ok_When_Version_Alias_Used()
    {
        // Act
        var response = await App.Client.GetAsync(new Uri("/api/products?version=1.0", UriKind.Relative)).ConfigureAwait(false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}

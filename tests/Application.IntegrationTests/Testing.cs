// -----------------------------------------------------------------------------------
// Testing.cs 2023
// Copyright DAD RnD. All rights reserved.
// DAD Helpdesk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using MediatR;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using NetCa.Application.Common.Interfaces;
using NetCa.Application.Common.Models;
using NetCa.Infrastructure.Persistence;

namespace NetCa.Application.IntegrationTests;

/// <summary>
/// Testing
/// </summary>
[SetUpFixture]
public class Testing
{
    private static ITestDatabase _database;

    private static WebApplicationFactory<Program> _factory = null!;

    public static Mock<IUserAuthorizationService> AuthMock { get; set; }

    public static IServiceScopeFactory ScopeFactory { get; private set; }

    public static AppSetting AppSetting { get; private set; }

    [OneTimeSetUp]
    public async Task RunBeforeAnyTests()
    {
        try
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Test.json", true, true)
                .AddJsonFile($"appsettings.Test.Local.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            AppSetting = configuration.Get<AppSetting>();

            _factory = new CustomWebApplicationFactory(AppSetting);

            ScopeFactory = _factory.Services.GetRequiredService<IServiceScopeFactory>();

            _database = await TestDatabaseFactory.CreateAsync(AppSetting).ConfigureAwait(false);
        }
        catch (Exception)
        {
            // ignored
        }
    }

    public static async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request)
    {
        using var scope = ScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetService<IMediator>();

        return await mediator.Send(request).ConfigureAwait(false);
    }

    public static async Task AddAsync<TEntity>(TEntity entity)
        where TEntity : class
    {
        using var scope = ScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        context.Add(entity);

        await context.SaveChangesAsync().ConfigureAwait(false);
    }

    public static async Task<TEntity> FindAsync<TEntity>(params object[] keyValues)
        where TEntity : class
    {
        using var scope = ScopeFactory.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await context.FindAsync<TEntity>(keyValues).ConfigureAwait(false);
    }

    public static async Task<int> CountAsync<TEntity>()
        where TEntity : class
    {
        using var scope = ScopeFactory.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        return await context.Set<TEntity>().CountAsync().ConfigureAwait(false);
    }

    #region MockingData

    public static void MockUserId(Guid userId)
    {
        using var scope = ScopeFactory.CreateScope();
        var userAuthorizationService = scope.ServiceProvider.GetService<IUserAuthorizationService>();

        var mock = userAuthorizationService.GetAuthorizedUser();
        mock.UserId = userId;

        AuthMock.Setup(x => x.GetAuthorizedUser()).Returns(mock);
    }

    public static void MockEmail(string email = Constants.SystemEmail)
    {
        var mock = MockData.GetUserEmailInfo();
        mock.Email = email;

        AuthMock.Setup(x => x.GetEmailByUserIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mock);
    }

    public static void MockUserCustomerCode(string customerCode = "*")
    {
        using var scope = ScopeFactory.CreateScope();
        var userAuthorizationService = scope.ServiceProvider.GetService<IUserAuthorizationService>();

        var mock = userAuthorizationService.GetAuthorizedUser();
        mock.CustomerCode = customerCode;

        AuthMock.Setup(x => x.GetAuthorizedUser()).Returns(mock);
    }

    public static void MockAttribute(
        List<string> customerCode = null,
        List<string> plantCode = null,
        List<string> customerSiteCode = null,
        List<string> abc = null)
    {
        customerCode ??= new List<string> { "*" };
        plantCode ??= new List<string> { "*" };
        customerSiteCode ??= new List<string> { "*" };
        abc ??= new List<string> { "*" };

        var dict = new Dictionary<string, List<string>>
        {
            { Constants.CustomerName, customerCode },
            { Constants.PlantFieldName, plantCode },
            { Constants.CustomerSiteFieldName, customerSiteCode },
            { Constants.ABCFieldName, abc }
        };

        AuthMock.Setup(x => x.GetUserAttributesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(dict);
    }

    #endregion

    public static async Task ResetData()
    {
        try
        {
            await _database.ResetAsync().ConfigureAwait(false);
        }
        catch (Exception)
        {
            // ignored
        }
    }

    [OneTimeTearDown]
    public static async Task RunAfterAnyTests()
    {
        await ResetData().ConfigureAwait(false);
        await _database.DisposeAsync().ConfigureAwait(false);
        await _factory.DisposeAsync().ConfigureAwait(false);
    }
}

// ------------------------------------------------------------------------------------
// Testing.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using MsCbm.Api;
using MsCbm.Application.Common.Interfaces;
using MsCbm.Application.Common.Models;
using MsCbm.Infrastructure.Persistence;
using NUnit.Framework;

namespace MsCbm.Application.IntegrationTests
{
    /// <summary>
    /// Testing
    /// </summary>
    [SetUpFixture]
    public class Testing
    {
        private static IConfigurationRoot _configuration;
        private static ServiceCollection _services;
        private static Mock<IRedisService> _redisMock;

        public static IServiceScopeFactory ScopeFactory { get; private set; }

        public static Mock<IUserAuthorizationService> AuthMock { get; private set; }

        public static Mock<IProducerService> ProduceMock { get; private set; }

        [OneTimeSetUp]
        public void RunBeforeAnyTests()
        {
            try
            {
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.Test.json", false, true)
                    .AddJsonFile("appsettings.Test.Local.json", optional: true, reloadOnChange: true)
                    .AddEnvironmentVariables();

                _configuration = builder.Build();

                var startup = new Startup(_configuration);

                _services = new ServiceCollection();

                _services.AddSingleton(Mock.Of<IHostingEnvironment>(x => x.EnvironmentName == "Test" && x.ApplicationName == "MsCbm.Api"));
                _services.AddSingleton(Mock.Of<IWebHostEnvironment>(x => x.EnvironmentName == "Test" && x.ApplicationName == "MsCbm.Api"));

                _services.AddLogging();

                startup.ConfigureServices(_services);

                var currentUserServiceDescriptor = _services.FirstOrDefault(d => d.ServiceType == typeof(IUserAuthorizationService));

                _services.Remove(currentUserServiceDescriptor);

                AuthMock = new Mock<IUserAuthorizationService>();
                AuthMock.Setup(x => x.GetAuthorizedUser()).Returns(MockData.GetAuthorizedUser());
                AuthMock.Setup(x => x.GetUserNameSystem()).Returns(Constants.SystemName);

                _services.AddTransient(provider => AuthMock.Object);

                ProduceMock = new Mock<IProducerService>();
                ProduceMock.Setup(x => x.SendAsync(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(true);
                _services.AddSingleton(provider => ProduceMock.Object);

                _redisMock = new Mock<IRedisService>();
                _redisMock.Setup(x => x.SaveSetAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string[]>(), false));
                _redisMock.Setup(x => x.SaveSubAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), false)).ReturnsAsync("KEYS");
                _services.AddSingleton(provider => _redisMock.Object);

                ScopeFactory = _services.BuildServiceProvider().GetService<IServiceScopeFactory>();

                EnsureDatabase();
            }
            catch (Exception e)
            {
                throw new Exception(e.ToString(), e);
            }
        }

        private static void EnsureDatabase()
        {
            using var scope = ScopeFactory.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            context.Database.Migrate();
        }

        public static async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request)
        {
            using var scope = ScopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetService<IMediator>();

            return await mediator.Send(request);
        }

        public static async Task AddAsync<TEntity>(TEntity entity)
            where TEntity : class
        {
            using var scope = ScopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            context.Add(entity);

            await context.SaveChangesAsync();
        }

        public static void MockUserId(Guid userId)
        {
            using var scope = ScopeFactory.CreateScope();
            var userAuthorizationService = scope.ServiceProvider.GetService<IUserAuthorizationService>();

            var mock = userAuthorizationService.GetAuthorizedUser();
            mock.UserId = userId;

            AuthMock.Setup(x => x.GetAuthorizedUser()).Returns(mock);
            _services.AddTransient(provider => AuthMock.Object);
        }

        public static void MockEmail(string email = Constants.SystemEmail)
        {
            var mock = MockData.GetUserEmailInfo();
            mock.Email = email;

            AuthMock.Setup(x => x.GetEmailByUserIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(mock);
            _services.AddTransient(provider => AuthMock.Object);
        }

        public static void MockUserCustomerCode(string customerCode = "*")
        {
            using var scope = ScopeFactory.CreateScope();
            var userAuthorizationService = scope.ServiceProvider.GetService<IUserAuthorizationService>();

            var mock = userAuthorizationService.GetAuthorizedUser();
            mock.CustomerCode = customerCode;

            AuthMock.Setup(x => x.GetAuthorizedUser()).Returns(mock);
            _services.AddTransient(provider => AuthMock.Object);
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
            _services.AddTransient(provider => AuthMock.Object);

            ScopeFactory = _services.BuildServiceProvider().GetService<IServiceScopeFactory>();
        }

        public static async void ResetData()
        {
            await Task.Delay(0);
            // ApplicationDbContextFactory.Destroy(DbContext as ApplicationDbContext);
        }

        [OneTimeTearDown]
        public void RunAfterAnyTests()
        {
            ResetData();
        }
    }
}
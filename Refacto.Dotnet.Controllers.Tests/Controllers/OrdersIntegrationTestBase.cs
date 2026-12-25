using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Refacto.DotNet.Controllers.Application;
using Refacto.DotNet.Controllers.Infrastructure.Database;
using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.DotNet.Controllers.Services;

namespace Refacto.Dotnet.Controllers.Tests.Controllers
{
    public abstract class OrdersIntegrationTestBase : IClassFixture<WebApplicationFactory<Program>>
    {
        protected static readonly DateTime Now = new(2024, 6, 15, 10, 30, 0);

        private readonly WebApplicationFactory<Program> _factory;
        private readonly AppDbContext _context;

        protected Mock<INotificationService> NotificationServiceMock { get; } = new();

        protected OrdersIntegrationTestBase(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                _ = builder.ConfigureServices(services =>
                {
                    ServiceDescriptor? descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                    if (descriptor != null)
                    {
                        _ = services.Remove(descriptor);
                    }

                    // Add ApplicationDbContext using an in-memory database for testing
                    _ = services.AddDbContext<AppDbContext>(options =>
                    {
                        _ = options.UseInMemoryDatabase($"InMemoryDbForTesting-{GetType()}");
                    });
                    _ = services.AddScoped(_ => NotificationServiceMock.Object);
                    _ = services.AddSingleton(Mock.Of<IClock>(clock => clock.Now == Now));
                });
            });

            IServiceScope scope = _factory.Services.CreateScope();
            _context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            _ = _context.Database.EnsureDeleted();
            _ = _context.Database.EnsureCreated();
        }

        protected async Task<long> SaveOrderAsync(params Product[] products)
        {
            Order order = new() { Items = products.ToList() };
            _ = _context.Orders.Add(order);
            _ = await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();
            return order.Id;
        }

        protected async Task<HttpResponseMessage> PostProcessOrderAsync(long orderId)
        {
            return await _factory.CreateClient().PostAsync($"/orders/{orderId}/processOrder", null);
        }

        protected async Task ProcessOrderContainingAsync(params Product[] products)
        {
            long orderId = await SaveOrderAsync(products);
            HttpResponseMessage response = await PostProcessOrderAsync(orderId);
            _ = response.EnsureSuccessStatusCode();
        }

        protected async Task<int> GetStockAsync(Product product)
        {
            Product savedProduct = await _context.Products.AsNoTracking().SingleAsync(p => p.Id == product.Id);
            return savedProduct.Available;
        }
    }
}

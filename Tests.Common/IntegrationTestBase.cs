using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Tests.Common;

public abstract class IntegrationTestBase : IClassFixture<IntegrationWebApplicationFactory>, IAsyncLifetime
{
    protected readonly IntegrationWebApplicationFactory Factory;
    protected readonly HttpClient Client;
    protected readonly BookCatalogDbContext Context;
    private readonly IServiceScope _scope;

    protected IntegrationTestBase(IntegrationWebApplicationFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();

        _scope = factory.Services.CreateScope();
        Context = _scope.ServiceProvider.GetRequiredService<BookCatalogDbContext>();
    }

    public virtual async Task InitializeAsync()
    {
        await Task.CompletedTask;
    }

    public virtual async Task DisposeAsync()
    {
        _scope?.Dispose();
        await Task.CompletedTask;
    }

    protected async Task SaveChangesAsync()
    {
        await Context.SaveChangesAsync();
    }
}

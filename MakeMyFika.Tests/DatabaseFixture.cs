
using MakeMyFika.Web.Data;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;

public class DatabaseFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container = new MsSqlBuilder(
        "mcr.microsoft.com/mssql/server:2022-latest"
        ).Build();
    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    public FikaDbContext CreateContext() => new(
        new DbContextOptionsBuilder<FikaDbContext>()
        .UseSqlServer(_container.GetConnectionString())
        .Options
    );
}
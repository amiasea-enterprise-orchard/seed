
using Amiasea.Tannin.Data.Core;
using Amiasea.Tannin.Seed.Core;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContextFactory<CoreDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("tannin")));

builder.Services.AddTransient<Worker>();

using var host = builder.Build();

var worker = host.Services.GetRequiredService<Worker>();

await worker.ExecuteAsync(CancellationToken.None);

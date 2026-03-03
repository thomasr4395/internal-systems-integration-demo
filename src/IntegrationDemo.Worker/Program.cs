using IntegrationDemo.Worker;
using IntegrationDemo.Data;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var cs = builder.Configuration.GetConnectionString("IntegrationDemo");
    options.UseSqlServer(cs);
});
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();

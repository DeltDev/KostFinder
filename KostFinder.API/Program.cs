using KostFinder.Application.Configurations;
using KostFinder.Infrastructure;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var storageRootPath = app.Configuration.GetValue<string>($"{FileStorageOptions.SectionName}:RootPath")
                      ?? FileStorageOptions.DefaultRootPath;
var storageRequestPath = app.Configuration.GetValue<string>($"{FileStorageOptions.SectionName}:RequestPath")
                         ?? FileStorageOptions.DefaultRequestPath;

var imagesPath = Path.IsPathRooted(storageRootPath)
    ? storageRootPath
    : Path.Combine(app.Environment.ContentRootPath, storageRootPath);

Directory.CreateDirectory(imagesPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imagesPath),
    RequestPath = "/" + storageRequestPath.Trim('/')
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
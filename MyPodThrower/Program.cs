#pragma warning disable SA1200
using Microsoft.Extensions.FileProviders;
using MyPodThrower.Data;
using Passwordless;
#pragma warning restore SA1200

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.Configure<PasswordlessOptions>(
    builder.Configuration.GetRequiredSection("Passwordless")
);

builder.Services.AddPasswordlessSdk(options => {
    builder.Configuration.GetRequiredSection("Passwordless").Bind(options);
});

builder.Services.AddDbContext<ThrowerDataContext>();



builder.Services.AddSession();

IConfigurationSection pwSection = builder.Configuration.GetSection("Passwordless");

WebApplication app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error");
    
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

using (IServiceScope scope = app.Services.CreateScope()) {
    ThrowerDataContext db = scope.ServiceProvider.GetRequiredService<ThrowerDataContext>();
    db.Database.EnsureCreated();
}

app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, "Audio")),
    RequestPath = "/Audio"
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
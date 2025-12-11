using TodoDotNet.Components;
using TodoDotNet.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers(); //Register controllers
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddSwaggerGen(); //generates the swagger page
builder.Services.AddDbContext<ItemsContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ItemsContext")
                      ?? throw new InvalidOperationException("This is a test")));

//
var app = builder.Build();

app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
// Add this block to create the DB if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ItemsContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
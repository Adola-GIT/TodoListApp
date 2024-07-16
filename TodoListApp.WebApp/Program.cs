using TodoListApp.Services.WebApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpClient<TodoListWebApiService>(client =>
{
#pragma warning disable S1075 // URIs should not be hardcoded
    client.BaseAddress = new Uri("http://localhost:22957"); // your actual API URL
#pragma warning restore S1075 // URIs should not be hardcoded
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();


builder.Services.AddLogging(config =>
{
    _ = config.AddConsole();
    _ = config.AddDebug();
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

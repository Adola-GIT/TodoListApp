using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Services;
using TodoListApp.Services.DatabaseInterface;
using TodoListApp.Services.WebApi;
using TodoListApp.WebApi.Models.Configuratios;
using TodoListApp.WebApp.Areas.Identity.Data;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("TodoListDbContextConnection") ?? throw new InvalidOperationException("Connection string 'TodoListDbContextConnection' not found.");

builder.Services.AddDbContext<TodoListDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<TodoListUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<TodoListDbContext>();

// Add services to the container.
builder.Services.AddScoped<ITodoListService, TodoListWebApiService>();
builder.Services.AddScoped<ITodoListItemService, TodoListItemWebApiService>();
builder.Services.AddScoped<IAssignedTodoListService, AssignedTodoListWebApiService>();
builder.Services.AddScoped<ITagsService, TagsWebApiService>();
builder.Services.AddScoped<ICommentsDatabaseService, CommentsWebApiService>();
builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection("ApiSettings"));

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddHttpClient<TodoListWebApiService>(client =>
{
#pragma warning disable S1075 // URIs should not be hardcoded
    client.BaseAddress = new Uri("http://localhost:22957"); // your actual API URL
#pragma warning restore S1075 // URIs should not be hardcoded
});
builder.Services.AddHttpClient<TodoListItemWebApiService>(client =>
{
#pragma warning disable S1075 // URIs should not be hardcoded
    client.BaseAddress = new Uri("http://localhost:22957"); // your actual API URL
#pragma warning restore S1075 // URIs should not be hardcoded
});


builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireUppercase = false;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    _ = app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TodoList}/{action=Index}/{id?}/{listId?}");

app.MapRazorPages();

app.Run();

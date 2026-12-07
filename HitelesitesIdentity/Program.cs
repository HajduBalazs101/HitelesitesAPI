using HitelesitesIdentity.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<HitelesitContext>(options => {
    string connStr = builder.Configuration.GetConnectionString("HitelesitConnection");
    options.UseMySQL(connStr);
});
var app = builder.Build();



app.Run();

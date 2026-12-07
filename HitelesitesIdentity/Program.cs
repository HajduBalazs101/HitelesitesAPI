using HitelesitesIdentity.Models;
using Microsoft.EntityFrameworkCore;
using HitelesitesIdentity;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddIdentityServer(options =>
{
    options.IssuerUri = "http://localhost:5000"; // <--- Ez lesz az "iss" (Issuer) a tokenben
})
.AddInMemoryApiScopes(Config.ApiScopes)
.AddInMemoryApiResources(Config.ApiResources)   // <--- Ez adja az "aud" (Audience) mezőt
.AddInMemoryClients(Config.Clients)
.AddResourceOwnerValidator<HitelesitesPasswordValidator>()
.AddProfileService<HitelesitesProfileService>()
.AddDeveloperSigningCredential();

builder.Services.AddDbContext<HitelesitContext>(options => {
    string connStr = builder.Configuration.GetConnectionString("HitelesitConnection");
    options.UseMySQL(connStr);
});
var app = builder.Build();
app.UseIdentityServer();
app.Run();

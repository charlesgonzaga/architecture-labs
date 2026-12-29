using MyBank.Api.Endpoints;
using MyBank.Api.Extensions;
using MyBank.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMyBank(builder.Configuration);
builder.AddMyBankAuth();
builder.AddMyBankHttp();
builder.AddMyBankOpenApi();

var app = builder.Build();

app.UseMyBankPipeline();

app.MapMyBankApiDocs();
app.MapDevTokenEndpoint();
app.MapAccountEndpoints();
app.MapHealthEndpoints();

app.Run();

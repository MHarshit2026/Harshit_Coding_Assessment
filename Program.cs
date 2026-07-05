using Harshit_Coding_Assessment.Features.Drugs;
using Harshit_Coding_Assessment.Features.Sales;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<DrugStore>();
builder.Services.AddSingleton<SalesLedger>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();

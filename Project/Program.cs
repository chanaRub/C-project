using Dal;
using Bl;
;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

builder.Services.AddControllers();
//builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

DBactions db = new DBactions(builder.Configuration);
string connStr = db.GetConnectionString("SiteDB");
builder.Services.AddSingleton<BlManager>(x => new BlManager(connStr));
builder.Services.AddSingleton<DBactions>();




//builder.Services.AddDbContext<serverContext>(opt => opt.UseSqlServer(connStr));
//builder.Services.AddScoped<IBrideRepo, BrideRepo>();
//builder.Services.AddScoped<IBrideRepoBl, BrideRepoBl>();




app.MapControllers();

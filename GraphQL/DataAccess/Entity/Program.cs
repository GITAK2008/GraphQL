using GraphQL.DataAccess.DAO;
using GraphQL.DataAccess.Data;
using GraphQL.DataAccess.Entity;
using HotChocolate.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();
builder.Services.AddDbContext<TransportDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddGraphQLServer().AddQueryType<Query>().AddMutationType<Mutation>();
builder.Services.AddScoped<ClientRepository, ClientRepository>();
builder.Services.AddScoped<DriverRepository, DriverRepository>();
builder.Services.AddScoped<VehicleRepository, VehicleRepository>();
builder.Services.AddScoped<TripSheetRepository, TripSheetRepository>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors(cors => cors
.AllowAnyMethod()
.AllowAnyHeader()
.SetIsOriginAllowed(origin => true)
.AllowCredentials()
);
app.UseWebSockets();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TransportDbContext>();
    DataSeeder.SeedData(db);
}
app.MapGraphQL("/graphgl").WithOptions(new HotChocolate.AspNetCore.GraphQLServerOptions
{
    Tool = {ServeMode=GraphQLToolServeMode.Embedded}
});
app.Run();

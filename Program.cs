var builder = WebApplication.CreateBuilder(args);

// Services for the container
builder.Services.AddControllers();

// Swagger 
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger for dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

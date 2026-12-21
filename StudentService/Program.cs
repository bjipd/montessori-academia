using StudentService.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

//data context 

builder.Services.AddScoped<IStudentRepository, StudentRepository>();

//add swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
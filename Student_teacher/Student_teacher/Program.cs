using MediatR;
using Microsoft.EntityFrameworkCore;
using Student_teacher.Application.Command;
using Student_teacher.Application.Interface;
using Student_teacher.Application.Queries;
using Student_teacher.Infrastructure.Data;
using Student_teacher.Infrastructure.Repositories;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IStudentRepository, StudentRepository>();

builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
builder.Services.AddMediatR(typeof(CreateTeacherCommand).Assembly);
builder.Services.AddMediatR(typeof(GetTeachersQuery).Assembly);
builder.Services.AddMediatR(typeof(GetTeacherByIdQuery).Assembly);

builder.Services.AddMediatR(typeof(UpdateTeacherCommand).Assembly);
builder.Services.AddMediatR(typeof(DeleteTeacherCommand).Assembly);



builder.Services.AddMediatR(typeof(CreateStudentCommand).Assembly);

builder.Services.AddMediatR(typeof(GetStudentsQuery).Assembly);
builder.Services.AddMediatR(typeof(GetStudentByIdQuery).Assembly);

builder.Services.AddMediatR(typeof(UpdateStudentCommand).Assembly);
builder.Services.AddMediatR(typeof(DeleteStudentCommand).Assembly);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();
app.Run();


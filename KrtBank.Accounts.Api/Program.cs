using KrtBank.Accounts.Application.Interfaces;
using KrtBank.Accounts.Application.UseCases;
using KrtBank.Accounts.Infrastructure.Persistence;
using KrtBank.Accounts.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using KrtBank.Accounts.Application.Events;
using KrtBank.Accounts.Infrastructure.Events;
using KrtBank.Accounts.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AccountsDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IAccountRepository, AccountRepository>();

builder.Services.AddScoped<CreateAccountUseCase>();
builder.Services.AddScoped<GetAccountByIdUseCase>();
builder.Services.AddScoped<UpdateAccountUseCase>();
builder.Services.AddScoped<DeleteAccountUseCase>();

builder.Services.AddMemoryCache();

builder.Services.AddScoped<IAccountEventPublisher, ConsoleAccountEventPublisher>();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

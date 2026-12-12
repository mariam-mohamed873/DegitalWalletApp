using DegitalWallet.Application.Interfaces;
using DegitalWallet.Application.Interfaces.IQueryRepository;
using DegitalWallet.Application.Interfaces.IRepositories;
using DegitalWallet.Application.Services;
using DegitalWallet.Application.Services.BackgrounJobs;
using DegitalWallet.Application.UseCases.RecieveMoney;
using DegitalWallet.Application.UseCases.SendMoney;
using DegitalWallet.Application.Validators;
using DegitalWallet.Persistance.DBContext;
using DegitalWallet.Persistance.QueryRepository;
using DegitalWallet.Persistance.Repositories;
using Hangfire;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<DegitalWalletContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));

//register services and repositories//

//repositories
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IUserTransactionRepository, UserTransactionRepository>();
builder.Services.AddScoped<IUserBankAccountRepository, UserBankAccountRepository>();

builder.Services.AddScoped<IUserBankAccountQueryRepository, UserBankAccountQueryRepository>();
builder.Services.AddScoped<ITransactionQueryRepository, TransactionQueryRepository>();

//services
builder.Services.AddScoped<ITransactionParsingService, TransactionParsingService>();
builder.Services.AddScoped<IRecurringJobService, RecurringJobService>();

//commands
builder.Services.AddScoped<IAddTranasactionsCommand, AddTranasactionsCommand>();
builder.Services.AddScoped<ICreateTransferTransactionCommand, CreateTransferTransactionCommand>();

//validators
builder.Services.AddScoped<CreateTransferTransactionModelValidator>();

builder.Services.AddSwaggerGen();

builder.Services.Configure<RecurringJobSettings>(builder.Configuration.GetSection("CronSettings"));
builder.Services.AddHangfire(configuration =>
{
    configuration.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddHangfireServer(options =>
{
    options.Queues = new[] { "default" };
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var recurringJobService = scope.ServiceProvider.GetRequiredService<IRecurringJobService>();

    recurringJobService.Schedule();
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHangfireDashboard("/hangfire");
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

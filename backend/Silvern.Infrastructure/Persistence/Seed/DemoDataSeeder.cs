using Microsoft.EntityFrameworkCore;
using Silvern.Application.Interfaces.Security;
using Silvern.Domain.Entities;
using Silvern.Domain.Enums;

namespace Silvern.Infrastructure.Persistence.Seed;

public class DemoDataSeeder
{
    public const string DemoName = "Usuario Demo";
    public const string DemoEmail = "demo@silvern.test";
    public const string DemoPassword = "Clave1234";

    private const int SalaryDay = 1;
    private const int FreelanceDay = 15;
    private const int MonthsToSeed = 2;

    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly TimeProvider _timeProvider;

    public DemoDataSeeder(AppDbContext context, IPasswordHasher passwordHasher, TimeProvider timeProvider)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _timeProvider = timeProvider;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Users.AnyAsync(user => user.Email == DemoEmail, cancellationToken))
        {
            return;
        }

        var user = new User(DemoName, DemoEmail, _passwordHasher.Hash(DemoPassword));
        _context.Users.Add(user);
        // El usuario necesita su Id antes de crear las entidades que lo referencian
        await _context.SaveChangesAsync(cancellationToken);

        var food = new Category("Alimentación", user.Id);
        var transport = new Category("Transporte", user.Id);
        var housing = new Category("Vivienda", user.Id);
        var leisure = new Category("Ocio", user.Id);
        var health = new Category("Salud", user.Id);
        _context.Categories.AddRange(food, transport, housing, leisure, health);
        await _context.SaveChangesAsync(cancellationToken);

        // Hora local para que el dia actual coincida con el del usuario y no con UTC
        var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);

        for (var offset = 0; offset < MonthsToSeed; offset++)
        {
            var month = new DateOnly(today.Year, today.Month, 1).AddMonths(-offset);
            // En el mes actual ninguna fecha pasa de hoy para no sembrar movimientos futuros
            var lastDay = offset == 0 ? today.Day : DateTime.DaysInMonth(month.Year, month.Month);
            AddMonth(user.Id, month, lastDay, food, transport, housing, leisure, health);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private void AddMonth(
        int userId,
        DateOnly month,
        int lastDay,
        Category food,
        Category transport,
        Category housing,
        Category leisure,
        Category health)
    {
        DateOnly Day(int day) => new(month.Year, month.Month, Math.Min(day, lastDay));

        _context.Incomes.AddRange(
            new Income(2500.00m, Day(SalaryDay), "Salario", "Pago mensual", userId),
            new Income(320.50m, Day(FreelanceDay), "Freelance", null, userId));

        _context.Expenses.AddRange(
            new Expense(600.00m, Day(2), "Alquiler", PaymentMethod.Transfer, housing, userId),
            new Expense(180.25m, Day(5), "Supermercado", PaymentMethod.Card, food, userId),
            new Expense(150.00m, Day(12), "Compra semanal", PaymentMethod.Card, food, userId),
            new Expense(119.75m, Day(20), "Restaurante", PaymentMethod.Cash, food, userId),
            new Expense(35.00m, Day(8), "Transporte público", PaymentMethod.Cash, transport, userId),
            new Expense(25.00m, Day(18), "Taxi", PaymentMethod.Card, transport, userId),
            new Expense(80.00m, Day(10), "Cine y salida", PaymentMethod.Card, leisure, userId),
            new Expense(40.00m, Day(22), "Farmacia", PaymentMethod.Cash, health, userId));

        _context.Budgets.AddRange(
            new Budget(month.Year, month.Month, 400.00m, food, userId),
            new Budget(month.Year, month.Month, 100.00m, transport, userId),
            new Budget(month.Year, month.Month, 150.00m, leisure, userId));
    }
}

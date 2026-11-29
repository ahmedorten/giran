using Giran.Application.Common;
using Giran.Domain.Entities;
using Giran.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Giran.Infrastructure.Persistence;

/// <summary>Creates the roles, demo accounts and a realistic sample building on first run.</summary>
public static class DbSeeder
{
    public const string AdminEmail = "admin@giran.app";
    public const string AdminPassword = "Admin@12345";
    public const string ManagerEmail = "manager@giran.app";
    public const string ManagerPassword = "Manager@12345";
    public const string ResidentEmail = "resident@giran.app";
    public const string ResidentPassword = "Resident@12345";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");
        var db = provider.GetRequiredService<AppDbContext>();

        if (db.Database.IsRelational() && db.Database.GetMigrations().Any())
        {
            await db.Database.MigrateAsync(cancellationToken);
        }
        else
        {
            await db.Database.EnsureCreatedAsync(cancellationToken);
        }

        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }

        var users = provider.GetRequiredService<UserManager<AppUser>>();
        var admin = await EnsureUserAsync(users, AdminEmail, AdminPassword, "مدير النظام", Roles.Admin);
        var manager = await EnsureUserAsync(users, ManagerEmail, ManagerPassword, "محمود عبد الرحمن", Roles.Manager);
        var resident = await EnsureUserAsync(users, ResidentEmail, ResidentPassword, "سارة حسن", Roles.Resident);

        if (await db.Buildings.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Demo data already present.");
            return;
        }

        var today = DateTime.UtcNow;
        var building = new Building
        {
            Name = "عمارة الياسمين",
            Address = "١٢ شارع الياسمين، المعادي",
            City = "القاهرة",
            JoinCode = "YASMIN",
            MonthlyFee = 350m,
            Notes = "عمارة 4 أدوار، 8 وحدات، أسانسير واحد.",
            ManagerId = manager.Id,
            CreatedAt = today.AddMonths(-6)
        };

        db.Buildings.Add(building);

        var unitSpecs = new (string Number, int Floor, int Rooms)[]
        {
            ("1", 0, 2), ("2", 0, 3), ("3", 1, 3), ("4", 1, 2),
            ("5", 2, 3), ("6", 2, 3), ("7", 3, 2), ("8", 3, 3)
        };

        var units = unitSpecs.Select(spec => new Unit
        {
            BuildingId = building.Id,
            Number = spec.Number,
            Floor = spec.Floor,
            Rooms = spec.Rooms
        }).ToList();

        db.Units.AddRange(units);
        await db.SaveChangesAsync(cancellationToken);

        var residentSpecs = new (string Name, string Email, string Phone, int UnitIndex, bool IsOwner)[]
        {
            ("سارة حسن", ResidentEmail, "01001234567", 0, true),
            ("مصطفى كامل", "mostafa@example.com", "01007654321", 1, true),
            ("هند فؤاد", "hend@example.com", "01112345678", 2, false),
            ("كريم الشاذلي", "karim@example.com", "01223456789", 3, true),
            ("نهى سامي", "noha@example.com", "01098765432", 4, false),
            ("عمرو زكي", "amr@example.com", "01134567890", 5, true)
        };

        var residents = residentSpecs.Select(spec => new Resident
        {
            BuildingId = building.Id,
            UnitId = units[spec.UnitIndex].Id,
            UserId = spec.Email == ResidentEmail ? resident.Id : null,
            FullName = spec.Name,
            Email = spec.Email,
            Phone = spec.Phone,
            IsOwner = spec.IsOwner,
            JoinedAt = today.AddMonths(-5)
        }).ToList();

        db.Residents.AddRange(residents);

        var periods = new[]
        {
            today.AddMonths(-2).ToString("yyyy-MM"),
            today.AddMonths(-1).ToString("yyyy-MM"),
            today.ToString("yyyy-MM")
        };

        var random = new Random(1172);
        var payments = new List<Payment>();

        foreach (var period in periods)
        {
            var monthStart = DateTime.ParseExact(period + "-01", "yyyy-MM-dd", null);
            foreach (var unit in units)
            {
                var due = new Due
                {
                    BuildingId = building.Id,
                    UnitId = unit.Id,
                    Period = period,
                    Amount = building.MonthlyFee,
                    DueDate = monthStart.AddDays(9),
                    Status = DueStatus.Pending
                };

                var roll = random.Next(100);
                if (roll < 70)
                {
                    due.Status = DueStatus.Paid;
                    due.PaidAt = monthStart.AddDays(random.Next(1, 12));
                    payments.Add(new Payment
                    {
                        BuildingId = building.Id,
                        UnitId = unit.Id,
                        Due = due,
                        Amount = due.Amount,
                        Method = (PaymentMethod)random.Next(0, 4),
                        Reference = $"TRX-{random.Next(1000, 9999)}",
                        PaidAt = due.PaidAt!.Value,
                        RecordedByUserId = manager.Id
                    });
                }
                else if (roll < 82)
                {
                    due.Status = DueStatus.PartiallyPaid;
                    payments.Add(new Payment
                    {
                        BuildingId = building.Id,
                        UnitId = unit.Id,
                        Due = due,
                        Amount = 150m,
                        Method = PaymentMethod.Cash,
                        PaidAt = monthStart.AddDays(random.Next(5, 20)),
                        RecordedByUserId = manager.Id,
                        Note = "دفعة جزئية"
                    });
                }

                db.Dues.Add(due);
            }
        }

        db.Payments.AddRange(payments);

        var expenseSpecs = new (ExpenseCategory Category, string Title, decimal Amount, string Vendor, int DaysAgo)[]
        {
            (ExpenseCategory.Cleaning, "أجر عامل النظافة", 2500m, "أ. رجب", 8),
            (ExpenseCategory.Elevator, "صيانة الأسانسير الشهرية", 1200m, "شركة النيل للمصاعد", 12),
            (ExpenseCategory.Security, "أجر البواب", 3000m, "أ. سيد", 10),
            (ExpenseCategory.Utilities, "فاتورة كهرباء السلم", 480m, "شركة الكهرباء", 15),
            (ExpenseCategory.Repairs, "إصلاح طلمبة المياه", 950m, "ورشة الحاج فتحي", 35),
            (ExpenseCategory.Utilities, "فاتورة مياه", 260m, "شركة المياه", 33),
            (ExpenseCategory.Cleaning, "أدوات نظافة", 340m, "سوبر ماركت المدينة", 40),
            (ExpenseCategory.Landscaping, "تنسيق الحديقة", 600m, "مشاتل النخيل", 55)
        };

        db.Expenses.AddRange(expenseSpecs.Select(spec => new Expense
        {
            BuildingId = building.Id,
            Category = spec.Category,
            Title = spec.Title,
            Amount = spec.Amount,
            SpentAt = today.AddDays(-spec.DaysAgo),
            Vendor = spec.Vendor,
            CreatedByUserId = manager.Id
        }));

        db.MaintenanceRequests.AddRange(
            new MaintenanceRequest
            {
                BuildingId = building.Id,
                UnitId = units[2].Id,
                CreatedByUserId = resident.Id,
                Title = "تسريب مياه في سقف الحمام",
                Description = "فيه تسريب مياه ظاهر في سقف الحمام من الشقة اللي فوق، محتاج حد يبص عليه بسرعة.",
                Category = MaintenanceCategory.Plumbing,
                Priority = MaintenancePriority.High,
                Status = MaintenanceStatus.InProgress,
                CreatedAt = today.AddDays(-3)
            },
            new MaintenanceRequest
            {
                BuildingId = building.Id,
                UnitId = units[5].Id,
                CreatedByUserId = resident.Id,
                Title = "لمبة السلم في الدور الثاني",
                Description = "لمبة السلم بتقطع كل شوية، محتاجين تغييرها.",
                Category = MaintenanceCategory.Electrical,
                Priority = MaintenancePriority.Normal,
                Status = MaintenanceStatus.Open,
                CreatedAt = today.AddDays(-1)
            },
            new MaintenanceRequest
            {
                BuildingId = building.Id,
                UnitId = units[0].Id,
                CreatedByUserId = resident.Id,
                Title = "باب الجراج مش بيقفل",
                Description = "باب الجراج بيفضل مفتوح بعد ما العربيات تدخل.",
                Category = MaintenanceCategory.Structural,
                Priority = MaintenancePriority.Urgent,
                Status = MaintenanceStatus.Resolved,
                ResolutionNote = "تم تغيير الكالون وضبط الباب.",
                CreatedAt = today.AddDays(-20),
                ResolvedAt = today.AddDays(-17)
            });

        db.Announcements.AddRange(
            new Announcement
            {
                BuildingId = building.Id,
                AuthorUserId = manager.Id,
                Title = "صيانة الأسانسير يوم الخميس",
                Body = "الأسانسير هيتوقف يوم الخميس من ١٠ الصبح لحد ٢ الظهر للصيانة الدورية. شكرًا لتفهمكم.",
                IsPinned = true,
                PublishedAt = today.AddDays(-2)
            },
            new Announcement
            {
                BuildingId = building.Id,
                AuthorUserId = manager.Id,
                Title = "تسوية اشتراك شهر نوفمبر",
                Body = "الاشتراك الشهري ٣٥٠ جنيه، آخر ميعاد للدفع يوم ١٠ نوفمبر. اللي دفع قبل كده مفيش عليه حاجة.",
                IsPinned = false,
                PublishedAt = today.AddDays(-9)
            },
            new Announcement
            {
                BuildingId = building.Id,
                AuthorUserId = manager.Id,
                Title = "نتيجة صيانة طلمبة المياه",
                Body = "تم تغيير طلمبة المياه وتكلفتها ٩٥٠ جنيه، الفاتورة موجودة في صفحة المصاريف.",
                IsPinned = false,
                PublishedAt = today.AddDays(-30)
            });

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded demo building {Building} with {Units} units.", building.Name, units.Count);
    }

    private static async Task<AppUser> EnsureUserAsync(UserManager<AppUser> users, string email, string password, string fullName, string role)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new AppUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true
            };

            var created = await users.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                throw new InvalidOperationException($"Could not seed user {email}: {string.Join(", ", created.Errors.Select(e => e.Description))}");
            }
        }

        if (!await users.IsInRoleAsync(user, role))
        {
            await users.AddToRoleAsync(user, role);
        }

        return user;
    }
}

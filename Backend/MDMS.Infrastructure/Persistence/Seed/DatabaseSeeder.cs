
using MDMS.Domain.Entities;
using MDMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MDMS.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        // Prevent duplicate seeding.
        if (await context.Users.AnyAsync())
        {
            Console.WriteLine("Database already contains users.");
            return;
        }

        var random = new Random(SeedConstants.RandomSeed);

        var now = DateTime.UtcNow;

        var currentMonth = new DateTime(
            now.Year, now.Month, 1,
            0, 0, 0, DateTimeKind.Utc);

        var startMonth = currentMonth.AddMonths(
            -SeedConstants.MonthsOfHistory);

        // All inserts succeed together or are rolled back.
        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            // 1. Create zones.
            var zones = CreateZones();

            context.Zones.AddRange(zones);

            await context.SaveChangesAsync();

            // 2. Create users.
            var users = CreateUsers(zones);

            context.Users.AddRange(users);

            await context.SaveChangesAsync();

            // 3. Assign zone administrators.
            foreach (var zone in zones)
            {
                var admin = users.Single(u =>
                    u.ZoneId == zone.Id &&
                    u.Role == UserRole.ZoneAdmin);

                zone.AssignedAdminId = admin.Id;
            }

            await context.SaveChangesAsync();

            // 4. Create meters.
            var customers = users
                .Where(u => u.Role == UserRole.EndUser)
                .ToList();

            var meters = CreateMeters(
                customers, startMonth);

            context.Meters.AddRange(meters);

            await context.SaveChangesAsync();

            // 5. Generate readings, bills and bill days.
            GenerateConsumptionData(
                context,
                meters,
                random,
                startMonth,
                currentMonth,
                now);

            await context.SaveChangesAsync();

            // 6. Generate operational records.
            context.Alerts.AddRange(
                CreateAlerts(zones, meters, now));

            context.Notifications.AddRange(
                CreateNotifications(customers, now));

            context.AuditLogs.AddRange(
                CreateAuditLogs(users, now));

            await context.SaveChangesAsync();

            // Commit all changes.
            await transaction.CommitAsync();

            Console.WriteLine("MDMS sample data seeded successfully.");
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static List<Zone> CreateZones()
    {
        return new List<Zone>
        {
            new()
            {
                Name = "Bengaluru North",
                Location = "Hebbal",
                Pincode = "560024",
                Description = "Northern distribution zone"
            },
            new()
            {
                Name = "Bengaluru South",
                Location = "Jayanagar",
                Pincode = "560041",
                Description = "Southern distribution zone"
            },
            new()
            {
                Name = "Bengaluru East",
                Location = "Whitefield",
                Pincode = "560066",
                Description = "Eastern distribution zone"
            },
            new()
            {
                Name = "Bengaluru West",
                Location = "Rajajinagar",
                Pincode = "560010",
                Description = "Western distribution zone"
            }
        };
    }

    private static List<User> CreateUsers(
        List<Zone> zones)
    {
        var users = new List<User>
        {
            new()
            {
                Id = SeedConstants.EnterpriseAdminId,
                Name = "Enterprise Administrator",
                Email = "enterprise@mdms.example",
                Role = UserRole.EnterpriseAdmin,
                Status = EntityStatus.Active
            }
        };

        string[] adminNames =
        {
            "Arun Kumar",
            "Priya Sharma",
            "Rahul Rao",
            "Sneha Reddy"
        };

        string[] customerNames =
        {
            "Ramesh Kumar",
            "Suresh Rao",
            "Ananya Sharma",
            "Kavya Reddy",
            "Vikram Gowda",
            "Meera Patel",
            "Aditya Shetty",
            "Divya Kumar",
            "Kiran Rao",
            "Pooja Sharma",
            "Naveen Reddy",
            "Asha Gowda"
        };

        for (int z = 0; z < zones.Count; z++)
        {
            var zone = zones[z];

            users.Add(new User
            {
                Name = adminNames[z],
                Email = $"zoneadmin{z + 1}@mdms.example",
                Role = UserRole.ZoneAdmin,
                ZoneId = zone.Id,
                Status = EntityStatus.Active
            });

            for (int i = 0;
                i < SeedConstants.CustomersPerZone;
                i++)
            {
                int number =
                    z * SeedConstants.CustomersPerZone
                    + i + 1;

                users.Add(new User
                {
                    Name = customerNames[
                        (i + z) % customerNames.Length],

                    Email =
                        $"customer{number:D3}@mdms.example",

                    Phone = $"000{number:D7}",

                    Role = UserRole.EndUser,

                    ZoneId = zone.Id,

                    Status = EntityStatus.Active
                });
            }
        }

        return users;
    }

    private static List<Meter> CreateMeters(
        List<User> customers,
        DateTime startMonth)
    {
        var meters = new List<Meter>();

        int meterNumber = 1;

        foreach (var group in customers.GroupBy(
            c => c.ZoneId))
        {
            int customerIndex = 0;

            foreach (var customer in group)
            {
                // First three customers get two meters.
                int count = customerIndex < 3 ? 2 : 1;

                for (int m = 0; m < count; m++)
                {
                    string tariff = "Residential";

                    if (m == 1)
                    {
                        tariff = customerIndex == 2
                            ? "Industrial"
                            : "Commercial";
                    }

                    meters.Add(new Meter
                    {
                        MeterNumber =
                            $"MDMS-{meterNumber:D5}",

                        OwnerId = customer.Id,

                        ZoneId = customer.ZoneId!.Value,

                        Address =
                            $"Building {customerIndex + 1}, " +
                            $"Meter {m + 1}, Bengaluru",

                        TariffCategory = tariff,

                        Status = meterNumber % 15 == 0
                            ? EntityStatus.Deactivated
                            : EntityStatus.Active,

                        InstalledDate =
                            startMonth.AddMonths(-2),

                        LastReading = 0
                    });

                    meterNumber++;
                }

                customerIndex++;
            }
        }

        return meters;
    }

    private static void GenerateConsumptionData(
        ApplicationDbContext context,
        List<Meter> meters,
        Random random,
        DateTime startMonth,
        DateTime currentMonth,
        DateTime now)
    {
        foreach (var meter in meters)
        {
            decimal cumulativeReading =
                random.Next(1000, 5000);

            decimal rate = GetTariffRate(
                meter.TariffCategory);

            for (var month = startMonth;
                month < currentMonth;
                month = month.AddMonths(1))
            {
                int days = DateTime.DaysInMonth(
                    month.Year, month.Month);

                var bill = new Bill
                {
                    CustomerId = meter.OwnerId,
                    MeterId = meter.Id,
                    BillingMonth = month,
                    DueDate = month.AddMonths(1)
                        .AddDays(14),
                    CreatedAt = month.AddMonths(1)
                };

                decimal monthlyConsumption = 0;

                decimal monthlyAmount = 0;

                for (int day = 0; day < days; day++)
                {
                    var date = month.AddDays(day);

                    decimal consumption =
                        GenerateDailyConsumption(
                            meter.TariffCategory,
                            random,
                            date.Month);

                    cumulativeReading += consumption;

                    decimal dailyCost = Math.Round(
                        consumption * rate, 2);

                    monthlyConsumption += consumption;

                    monthlyAmount += dailyCost;

                    context.MeterReadings.Add(
                        new MeterReading
                        {
                            MeterId = meter.Id,

                            ReadingValue =
                                cumulativeReading,

                            Consumption = consumption,

                            ReadingTimestamp =
                                date.AddHours(23),

                            Source = "Smart Meter",

                            CreatedAt =
                                date.AddHours(23)
                        });

                    bill.BillDays.Add(new BillDay
                    {
                        BillId = bill.Id,

                        Date = date,

                        Reading = cumulativeReading,

                        Consumption = consumption,

                        Cost = dailyCost,

                        CreatedAt = date.AddHours(23)
                    });
                }

                bill.TotalConsumption =
                    monthlyConsumption;

                bill.Amount = monthlyAmount;

                // Generate different payment statuses.
                int paymentChance = random.Next(100);

                if (paymentChance < 75)
                {
                    bill.Status = BillStatus.Paid;

                    bill.PaidAmount = bill.Amount;

                    var paymentDate =
                        month.AddMonths(1)
                            .AddDays(random.Next(0, 14));

                    bill.PaidOn = paymentDate > now
                        ? now
                        : paymentDate;
                }
                else
                {
                    bill.Status = bill.DueDate < now
                        ? BillStatus.Overdue
                        : BillStatus.Pending;

                    bill.PaidAmount = 0;

                    bill.PaidOn = null;
                }

                context.Bills.Add(bill);
            }

            meter.LastReading = cumulativeReading;

            meter.LastSyncedAt =
                currentMonth.AddDays(-1).AddHours(23);
        }
    }

    private static decimal GetTariffRate(
        string category)
    {
        return category switch
        {
            "Commercial" =>
                SeedConstants.CommercialRate,

            "Industrial" =>
                SeedConstants.IndustrialRate,

            _ => SeedConstants.ResidentialRate
        };
    }

    private static decimal GenerateDailyConsumption(
        string category,
        Random random,
        int month)
    {
        decimal baseConsumption = category switch
        {
            "Commercial" => random.Next(15, 45),

            "Industrial" => random.Next(50, 120),

            _ => random.Next(3, 12)
        };

        // Higher consumption during summer.
        decimal seasonalFactor =
            month >= 3 && month <= 5
                ? 1.25m
                : 1.00m;

        decimal variation =
            (decimal)random.NextDouble();

        return Math.Round(
            (baseConsumption + variation)
            * seasonalFactor, 3);
    }

    private static List<Alert> CreateAlerts(
        List<Zone> zones,
        List<Meter> meters,
        DateTime now)
    {
        var alerts = new List<Alert>();

        foreach (var zone in zones)
        {
            var zoneMeters = meters
                .Where(m => m.ZoneId == zone.Id)
                .ToList();

            for (int i = 0; i < 6; i++)
            {
                bool maintenance = i == 5;

                var severity = (i % 3) switch
                {
                    0 => AlertSeverity.Critical,
                    1 => AlertSeverity.Warning,
                    _ => AlertSeverity.Information
                };

                alerts.Add(new Alert
                {
                    ZoneId = zone.Id,

                    MeterId = maintenance
                        ? null
                        : zoneMeters[i].Id,

                    Title = maintenance
                        ? "Scheduled Maintenance"
                        : "Meter Monitoring Alert",

                    Message = maintenance
                        ? "Routine maintenance is scheduled."
                        : $"Review meter " +
                          $"{zoneMeters[i].MeterNumber}.",

                    Type = maintenance
                        ? "Maintenance"
                        : "Meter Monitoring",

                    Severity = severity,

                    Status = (i % 3) switch
                    {
                        0 => AlertStatus.Pending,
                        1 => AlertStatus.Acknowledged,
                        _ => AlertStatus.Resolved
                    },

                    CreatedAt = now.AddDays(-i)
                });
            }
        }

        return alerts;
    }

    private static List<Notification>
        CreateNotifications(
            List<User> customers,
            DateTime now)
    {
        var notifications = new List<Notification>();

        foreach (var customer in customers)
        {
            notifications.Add(new Notification
            {
                UserId = customer.Id,

                Title = "Monthly Bill Available",

                Message =
                    "Your latest electricity bill " +
                    "is available for viewing.",

                Type = "Billing",

                IsRead = false,

                CreatedAt = now.AddDays(-1)
            });

            notifications.Add(new Notification
            {
                UserId = customer.Id,

                Title = "Consumption Summary",

                Message =
                    "Your monthly consumption " +
                    "summary is ready.",

                Type = "Consumption",

                IsRead = true,

                CreatedAt = now.AddDays(-5)
            });
        }

        return notifications;
    }

    private static List<AuditLog> CreateAuditLogs(
        List<User> users,
        DateTime now)
    {
        var logs = new List<AuditLog>();

        var admins = users
            .Where(u => u.Role != UserRole.EndUser)
            .ToList();

        string[] actions =
        {
            "Login",
            "View Dashboard",
            "View Meter",
            "View Report",
            "View Zone"
        };

        string[] resources =
        {
            "Authentication",
            "Dashboard",
            "Meters",
            "Reports",
            "Zones"
        };

        for (int i = 0; i < 40; i++)
        {
            int actionIndex = i % actions.Length;

            logs.Add(new AuditLog
            {
                UserId = admins[i % admins.Count].Id,

                Action = actions[actionIndex],

                Resource = resources[actionIndex],

                Status = "Success",

                Description =
                    $"Sample {actions[actionIndex]} event.",

                CreatedAt = now.AddHours(-i * 6)
            });
        }

        return logs;
    }
}

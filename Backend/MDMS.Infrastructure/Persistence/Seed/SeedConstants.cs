namespace MDMS.Infrastructure.Persistence.Seed;

public static class SeedConstants
{
    public const int RandomSeed = 42;

    public const int CustomersPerZone = 12;

    public const int MonthsOfHistory = 12;

    public const decimal ResidentialRate = 6.50m;

    public const decimal CommercialRate = 9.00m;

    public const decimal IndustrialRate = 11.00m;

    public static readonly Guid EnterpriseAdminId =
        Guid.Parse("10000000-0000-0000-0000-000000000001");
}
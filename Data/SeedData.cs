using Microsoft.AspNetCore.Identity;

namespace StudentApp.Data;

public static class SeedData
{
    public const string AdminRole = "Admin";
    public const string StudentRole = "Student";

    // Email мен құпиясөз конфигурациядан (user-secrets / environment variables) оқылады.
    // Нақты мәндер кодта да, репозиторийде де жазылмайды.
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(SeedData));

        foreach (var role in new[] { AdminRole, StudentRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Рөл жасалды: {Role}", role);
            }
        }

        await EnsureUserAsync(userManager, logger,
            config["Seed:AdminEmail"], config["Seed:AdminPassword"], AdminRole);
        await EnsureUserAsync(userManager, logger,
            config["Seed:StudentEmail"], config["Seed:StudentPassword"], StudentRole);
    }

    private static async Task EnsureUserAsync(
        UserManager<IdentityUser> userManager, ILogger logger,
        string? email, string? password, string role)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("{Role} аккаунты үшін Seed параметрлері берілмеген, өткізіп жіберілді.", role);
            return;
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                logger.LogError("{Role} аккаунтын жасау сәтсіз: {Errors}", role,
                    string.Join("; ", result.Errors.Select(e => e.Code)));
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}

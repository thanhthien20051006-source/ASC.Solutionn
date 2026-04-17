using ASC.Model.BaseTypes;
using ASC.Web.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ASC.Web.Data
{
    public class IdentitySeed : IIdentitySeed
    {
        public async Task Seed(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, IOptions<ApplicationSettings> options)
        {
            // Get All comma-separated roles
            var roles = options.Value.Roles.Split(new char[] { ',' });

            // Create roles if they don't exist
            foreach (var role in roles)
            {
                try
                {
                    if (!roleManager.RoleExistsAsync(role).Result)
                    {
                        IdentityRole storageRole = new IdentityRole
                        {
                            Name = role
                        };
                        IdentityResult roleResult = await roleManager.CreateAsync(storageRole);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }

            // Create admin if he doesn't exist
            var admin = await userManager.FindByEmailAsync(options.Value.AdminEmail);
            if (admin == null)
            {
                IdentityUser user = new IdentityUser
                {
                    UserName = options.Value.AdminName,
                    Email = options.Value.AdminEmail,
                    EmailConfirmed = true
                };

                IdentityResult result = await userManager.CreateAsync(user, options.Value.AdminPassword);

                // Only add claims/roles after the user is persisted successfully
                if (result.Succeeded)
                {
                    var createdAdmin = await userManager.FindByEmailAsync(options.Value.AdminEmail);
                    if (createdAdmin != null)
                    {
                        await userManager.AddClaimAsync(createdAdmin, new System.Security.Claims.Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", options.Value.AdminEmail));
                        await userManager.AddClaimAsync(createdAdmin, new System.Security.Claims.Claim("IsActive", "True"));
                        await userManager.AddToRoleAsync(createdAdmin, Roles.Admin.ToString());
                    }
                }
            }

            // Create a service engineer if he doesn't exist
            var engineer = await userManager.FindByEmailAsync(options.Value.EngineerEmail);
            if (engineer == null)
            {
                IdentityUser user = new IdentityUser
                {
                    UserName = options.Value.EngineerName,
                    Email = options.Value.EngineerEmail,
                    EmailConfirmed = true,
                    LockoutEnabled = false
                };

                IdentityResult result = await userManager.CreateAsync(user, options.Value.EngineerPassword);

                // Only add claims/roles after the user is persisted successfully
                if (result.Succeeded)
                {
                    var createdEngineer = await userManager.FindByEmailAsync(options.Value.EngineerEmail);
                    if (createdEngineer != null)
                    {
                        await userManager.AddClaimAsync(createdEngineer, new System.Security.Claims.Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", options.Value.EngineerEmail));
                        await userManager.AddClaimAsync(createdEngineer, new System.Security.Claims.Claim("IsActive", "True"));
                        await userManager.AddToRoleAsync(createdEngineer, Roles.Engineer.ToString());
                    }
                }
            }
        }
    }
}

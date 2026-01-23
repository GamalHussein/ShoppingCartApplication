using Microsoft.AspNetCore.Identity;
using ShoppingCart.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingCart.DataAccess.Data;
public static class DbInitializer
{
	public static async Task SeedRolesAndAdminAsync(UserManager<ApplicationUser> userManager,
													RoleManager<IdentityRole> roleManager)
	{
		
		if (!await roleManager.RoleExistsAsync("Admin"))
		{
			await roleManager.CreateAsync(new IdentityRole("Admin"));
		}

		
		string adminEmail = "gamal58hu@gmail.com";
		var adminUser = await userManager.FindByEmailAsync(adminEmail);

		if (adminUser == null)
		{
			adminUser = new ApplicationUser
			{
				UserName = adminEmail,
				Email = adminEmail,
				Address="Minya",
				City="Maghagh",
				EmailConfirmed = true 
			};

			string adminPassword = "Gamal@582002"; 
			var result = await userManager.CreateAsync(adminUser, adminPassword);

			if (result.Succeeded)
			{
				await userManager.AddToRoleAsync(adminUser, "Admin");
			}
		}
	}
}

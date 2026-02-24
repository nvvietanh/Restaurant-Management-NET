using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Builder;
using RestaurantManagementApp.Infrastructure.Data;
using RestaurantManagementApp.Domain.Models.Users.Authentication;
using RestaurantManagementApp.Domain.Models.Users.Rbac;
using RestaurantManagementApp.Domain.Models.Users.Employees;
using RestaurantManagementApp.Domain.Models.Catalog;

namespace RestaurantManagementApp.WebAPI.Seed
{
	/// <summary>
	/// Seed data chạy trong môi trường Dev
	/// </summary>
	public static class SeedData
	{
		public static void EnsureSeedData(WebApplication app)
		{
			if (!app.Environment.IsDevelopment()) return;

			using var scope = app.Services.CreateScope();
			var services = scope.ServiceProvider;
			var logger = services.GetService<ILoggerFactory>()?.CreateLogger("SeedData");

			try
			{
				var db = services.GetRequiredService<AppDbContext>();

				// convenience for dev: ensure DB created
				db.Database.EnsureCreated();

				// create demo user account + employee if not exists
				var userExists = db.UserAccounts.Any(u => u.Username == "demo");
				if (!userExists)
				{
					var hasher = services.GetService<Infrastructure.Security.IPasswordHasher>();
					var (hash, salt) = hasher != null
						? hasher.HashPassword("P@ssw0rd")
						: (System.Text.Encoding.UTF8.GetBytes("P@ssw0rd"), System.Text.Encoding.UTF8.GetBytes("salt"));

					var ua = new UserAccount
					{
						Username = "demo",
						Email = "demo@example.com",
						PasswordHash = hash,
						PasswordSalt = salt,
						IsActive = true,
						CreatedDate = DateTime.UtcNow,
						CreatedBy = Guid.Empty
					};
					db.UserAccounts.Add(ua);
					db.SaveChanges();

					var emp = new Employee
					{
						FirstName = "Demo",
						LastName = "User",
						IsActive = true,
						CreatedDate = DateTime.UtcNow,
						CreatedBy = Guid.Empty,
						UserAccountId = ua.Id
					};
					db.Employees.Add(emp);
					db.SaveChanges();
				}

				// RBAC seeding: create sample permissions & roles and assign to demo user
				if (!db.Permissions.Any())
				{
					var pOrderCreate = new Permission { Resource = "Order", Action = "Create", Description = "Create orders" };
					var pOrderRead = new Permission { Resource = "Order", Action = "Read", Description = "Read orders" };
					var pBillCreate = new Permission { Resource = "Bill", Action = "Create", Description = "Create bills" };
					var pMenuRead = new Permission { Resource = "Menu", Action = "Read", Description = "Read menu" };
					// PaymentMethod permissions for demo
					var pPmCreate = new Permission { Resource = "PaymentMethod", Action = "Create", Description = "Create payment methods" };
					var pPmUpdate = new Permission { Resource = "PaymentMethod", Action = "Update", Description = "Update payment methods" };
					var pPmDelete = new Permission { Resource = "PaymentMethod", Action = "Delete", Description = "Delete payment methods" };

					db.Permissions.AddRange(pOrderCreate, pOrderRead, pBillCreate, pMenuRead, pPmCreate, pPmUpdate, pPmDelete);
					db.SaveChanges();

					var adminRole = new Role { RoleName = "Admin", Description = "Administrator" };
					var cashierRole = new Role { RoleName = "Cashier", Description = "Cashier role" };
					db.Roles.AddRange(adminRole, cashierRole);
					db.SaveChanges();

					db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = pOrderCreate.Id });
					db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = pOrderRead.Id });
					db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = pBillCreate.Id });
					db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = pMenuRead.Id });
					db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = pPmCreate.Id });
					db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = pPmUpdate.Id });
					db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = pPmDelete.Id });

					db.RolePermissions.Add(new RolePermission { RoleId = cashierRole.Id, PermissionId = pBillCreate.Id });
					db.RolePermissions.Add(new RolePermission { RoleId = cashierRole.Id, PermissionId = pOrderRead.Id });
					db.SaveChanges();

					var demoUa = db.UserAccounts.FirstOrDefault(u => u.Username == "demo");
					if (demoUa != null)
					{
						// seed admin role to demo user for testing
						db.UserRoles.Add(new UserRole
						{
							UserAccountId = demoUa.Id,
							RoleId = adminRole.Id,
							AssignedAt = DateTime.UtcNow,
							AssignedBy = "system"
						});
						db.SaveChanges();
					}
				}

				// Ensure Catalog CRUD permissions exist and assign to Admin
				var admin = db.Roles.FirstOrDefault(r => r.RoleName == "Admin");
				if (admin != null)
				{
					var catalogPerms = new (string Resource, string Action, string Desc)[]
					{
						("Item", "Create", "Create items"),
						("Item", "Read", "Read items"),
						("Item", "Update", "Update items"),
						("Item", "Delete", "Delete items"),
						("ItemCategory", "Create", "Create item categories"),
						("ItemCategory", "Read", "Read item categories"),
						("ItemCategory", "Update", "Update item categories"),
						("ItemCategory", "Delete", "Delete item categories"),
						("ItemPrice", "Create", "Create item prices"),
						("ItemPrice", "Read", "Read item prices"),
						("ItemPrice", "Update", "Update item prices"),
						("ItemPrice", "Delete", "Delete item prices"),
					};

					foreach (var (res, act, desc) in catalogPerms)
					{
						var perm = db.Permissions.FirstOrDefault(p => p.Resource == res && p.Action == act);
						if (perm == null)
						{
							perm = new Permission { Resource = res, Action = act, Description = desc };
							db.Permissions.Add(perm);
							db.SaveChanges();
						}

						var hasRp = db.RolePermissions.Any(rp => rp.RoleId == admin.Id && rp.PermissionId == perm.Id);
						if (!hasRp)
						{
							db.RolePermissions.Add(new RolePermission { RoleId = admin.Id, PermissionId = perm.Id });
							db.SaveChanges();
						}
					}
				}

				// === Seed Catalog demo data: Categories, Items, and Prices ===
				if (!db.ItemCategories.Any())
				{
					var beverages = new ItemCategory { ItemCategoryName = "Beverages", Description = "Drinks and beverages", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.Empty };
					var appetizers = new ItemCategory { ItemCategoryName = "Appetizers", Description = "Starters", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.Empty };
					var mains = new ItemCategory { ItemCategoryName = "Main Dishes", Description = "Main course", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.Empty };
					var desserts = new ItemCategory { ItemCategoryName = "Desserts", Description = "Sweet treats", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.Empty };

					db.ItemCategories.AddRange(beverages, appetizers, mains, desserts);
					db.SaveChanges();
				}

				// Seed Items: ensure we have a healthy amount for lazy loading demo
				{
					var catLookup = db.ItemCategories.ToDictionary(c => c.ItemCategoryName, c => c);

					void Assign(string cat, Item item)
					{
						if (catLookup.TryGetValue(cat, out var c)) item.Categories.Add(c);
					}

					if (!db.Items.Any())
					{
						// initial baseline items
						var cola = new Item { ItemName = "Coca Cola", Description = "Chilled soft drink", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.Empty };
						var icedTea = new Item { ItemName = "Iced Tea", Description = "Refreshing tea with ice", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.Empty };
						var springRolls = new Item { ItemName = "Spring Rolls", Description = "Crispy veggie rolls", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.Empty };
						var beefPho = new Item { ItemName = "Beef Pho", Description = "Vietnamese beef noodle soup", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.Empty };
						var flan = new Item { ItemName = "Caramel Flan", Description = "Creamy caramel custard", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.Empty };

						Assign("Beverages", cola);
						Assign("Beverages", icedTea);
						Assign("Appetizers", springRolls);
						Assign("Main Dishes", beefPho);
						Assign("Desserts", flan);

						db.Items.AddRange(cola, icedTea, springRolls, beefPho, flan);
						db.SaveChanges();
					}

					// Top-up items to a target count for pagination demo
					const int targetItemCount = 200; // adjust as needed for demo
					var currentCount = db.Items.Count();
					if (currentCount < targetItemCount)
					{
						for (int i = currentCount + 1; i <= targetItemCount; i++)
						{
							var it = new Item
							{
								ItemName = $"Demo Item {i}",
								Description = "Sample demo item for pagination",
								IsActive = true,
								CreatedDate = DateTime.UtcNow,
								CreatedBy = Guid.Empty
							};
							// alternate category assignment for variety
							if (i % 4 == 0) Assign("Beverages", it);
							else if (i % 4 == 1) Assign("Appetizers", it);
							else if (i % 4 == 2) Assign("Main Dishes", it);
							else Assign("Desserts", it);
							db.Items.Add(it);
						}
						db.SaveChanges();
					}
				}

				// Seed prices for items that do not yet have any price
				{
					var now = DateTime.UtcNow;
					// find items with no prices
					var itemIdsWithPrices = db.ItemPrices.Select(p => p.ItemId).Distinct().ToHashSet();
					var itemsWithoutPrice = db.Items.Where(i => !itemIdsWithPrices.Contains(i.Id)).ToList();

					if (itemsWithoutPrice.Count > 0)
					{
						for (int idx = 0; idx < itemsWithoutPrice.Count; idx++)
						{
							var it = itemsWithoutPrice[idx];
							decimal basePrice = it.ItemName switch
							{
								"Coca Cola" => 15000m,
								"Iced Tea" => 12000m,
								"Spring Rolls" => 35000m,
								"Beef Pho" => 65000m,
								"Caramel Flan" => 30000m,
								_ => 50000m
							};

							db.ItemPrices.Add(new ItemPrice
							{
								ItemId = it.Id,
								Price = basePrice,
								Currency = "VND",
								PriceType = "Normal",
								EffectiveFrom = now.AddDays(-7),
								EffectiveTo = null,
								IsActive = true,
								// CreatedDate = now,
								CreatedBy = Guid.Empty
							});

							// occasional happy hour price
							if (it.ItemName.Contains("Demo Item") && idx % 3 == 0)
							{
								db.ItemPrices.Add(new ItemPrice
								{
									ItemId = it.Id,
									Price = basePrice * 0.9m,
									Currency = "VND",
									PriceType = "HappyHour",
									EffectiveFrom = now.AddDays(-2),
									EffectiveTo = now.AddDays(10),
									IsActive = true,
									// CreatedAt = now,
									CreatedBy = Guid.Empty
								});
							}
						}

						db.SaveChanges();
					}
				}
			}
			catch (Exception ex)
			{
				// don't throw on startup — just log the problem
				var loggerFactory = services.GetService<ILoggerFactory>();
				loggerFactory?.CreateLogger("SeedData").LogError(ex, "Failed to seed demo data");
			}
		}
	}
}

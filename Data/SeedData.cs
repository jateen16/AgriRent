using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Helpers;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Fast-path: if database already has users and equipment, skip heavy migration and seeding checks
        if (await context.Users.AnyAsync() && await context.EquipmentCategories.AnyAsync() && await context.Equipment.AnyAsync())
        {
            return;
        }

        // Ensure database is created and migrated
        await context.Database.MigrateAsync();

        // Seed Roles
        await SeedRolesAsync(roleManager);

        // Seed Admin User
        await SeedAdminUserAsync(userManager);

        // Seed Equipment Categories
        await SeedCategoriesAsync(context);

        // Seed Sample Users (Farmers, Owners, Organizations)
        await SeedSampleUsersAsync(userManager, context);

        // Seed Bookings, Payments, and Reviews
        await SeedBookingsAndReviewsAsync(context, userManager);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { "Admin", "Farmer", "Owner", "Organization" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager)
    {
        const string adminEmail = "admin@agrirent.com";

        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Administrator",
                Address = "Admin Office, Agricultural Hub",
                Village = "Shivajinagar",
                Taluka = "Haveli",
                District = "Pune",
                State = "Maharashtra",
                Pincode = "411005",
                IsVerified = true,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumber = "9999999999",
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }

    private static async Task SeedCategoriesAsync(ApplicationDbContext context)
    {
        if (await context.EquipmentCategories.AnyAsync())
            return;

        var categories = new List<EquipmentCategory>
        {
            new() { CategoryName = "Tractor", Description = "Agricultural tractors for plowing, tilling, and hauling", IconClass = "bi-truck" },
            new() { CategoryName = "Harvester", Description = "Combine harvesters and crop cutting machines", IconClass = "bi-scissors" },
            new() { CategoryName = "Rotavator", Description = "Rotary tillers for soil preparation", IconClass = "bi-gear" },
            new() { CategoryName = "Seed Drill", Description = "Precision seed sowing and planting equipment", IconClass = "bi-flower1" },
            new() { CategoryName = "Sprayer", Description = "Pesticide and fertilizer spraying equipment", IconClass = "bi-droplet" },
            new() { CategoryName = "Cultivator", Description = "Soil cultivation and weed control equipment", IconClass = "bi-tools" },
            new() { CategoryName = "Water Pump", Description = "Irrigation water pumps and motor sets", IconClass = "bi-water" },
            new() { CategoryName = "Thresher", Description = "Grain threshing and separating machines", IconClass = "bi-fan" },
        };

        context.EquipmentCategories.AddRange(categories);
        await context.SaveChangesAsync();
    }

    private static async Task SeedSampleUsersAsync(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        // --- Seed Farmers ---
        var farmerData = new[]
        {
            ("farmer1@example.com", "Rajesh Patil", "9876543001", "Khed", "Haveli", "Pune", "411001"),
            ("farmer2@example.com", "Sunil Jadhav", "9876543002", "Niphad", "Niphad", "Nashik", "422303"),
            ("farmer3@example.com", "Amit Deshmukh", "9876543003", "Karad", "Karad", "Satara", "415110"),
            ("farmer4@example.com", "Vijay Shinde", "9876543004", "Karveer", "Karveer", "Kolhapur", "416001"),
            ("farmer5@example.com", "Ganesh More", "9876543005", "Shahapur", "Shahapur", "Thane", "421601"),
        };

        foreach (var (email, name, phone, village, taluka, district, pincode) in farmerData)
        {
            if (await userManager.FindByEmailAsync(email) == null)
            {
                var farmer = new ApplicationUser
                {
                    UserName = email, Email = email, FullName = name, PhoneNumber = phone,
                    Village = village, Taluka = taluka, District = district, State = "Maharashtra",
                    Pincode = pincode, Address = $"{village}, {taluka}, {district}",
                    IsVerified = true, IsActive = true, EmailConfirmed = true, CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(farmer, "Farmer@123");
                if (result.Succeeded) await userManager.AddToRoleAsync(farmer, "Farmer");
            }
        }

        // --- Seed Equipment Owners ---
        var ownerData = new[]
        {
            ("owner1@example.com", "Prakash Kulkarni", "9876543011", "Baramati", "Baramati", "Pune", "413102"),
            ("owner2@example.com", "Sanjay Wagh", "9876543012", "Sinnar", "Sinnar", "Nashik", "422103"),
            ("owner3@example.com", "Manoj Pawar", "9876543013", "Indapur", "Indapur", "Pune", "413106"),
        };

        foreach (var (email, name, phone, village, taluka, district, pincode) in ownerData)
        {
            if (await userManager.FindByEmailAsync(email) == null)
            {
                var owner = new ApplicationUser
                {
                    UserName = email, Email = email, FullName = name, PhoneNumber = phone,
                    Village = village, Taluka = taluka, District = district, State = "Maharashtra",
                    Pincode = pincode, Address = $"{village}, {taluka}, {district}",
                    IsVerified = true, IsActive = true, EmailConfirmed = true, CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(owner, "Owner@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(owner, "Owner");

                    // Create EquipmentOwner profile
                    context.EquipmentOwners.Add(new EquipmentOwner
                    {
                        UserId = owner.Id,
                        OwnerType = OwnerType.PrivateOwner,
                        Description = $"{name}'s Farm Equipment Rental",
                        VerificationStatus = VerificationStatus.Approved,
                        AutoApproveBookings = false,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        // --- Seed Organizations (CHC) ---
        var orgData = new[]
        {
            ("org1@example.com", "Pune District CHC", "9876543021", "Shivajinagar", "Haveli", "Pune", "411005", "CHC-MH-PUNE-001"),
            ("org2@example.com", "Nashik Krishi Kendra", "9876543022", "Nashik Road", "Nashik", "Nashik", "422101", "CHC-MH-NSK-001"),
        };

        foreach (var (email, name, phone, village, taluka, district, pincode, regNumber) in orgData)
        {
            if (await userManager.FindByEmailAsync(email) == null)
            {
                var org = new ApplicationUser
                {
                    UserName = email, Email = email, FullName = name, PhoneNumber = phone,
                    Village = village, Taluka = taluka, District = district, State = "Maharashtra",
                    Pincode = pincode, Address = $"{village}, {taluka}, {district}",
                    IsVerified = true, IsActive = true, EmailConfirmed = true, CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(org, "Org@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(org, "Organization");

                    context.EquipmentOwners.Add(new EquipmentOwner
                    {
                        UserId = org.Id,
                        OwnerType = OwnerType.GovernmentCHC,
                        OrganizationName = name,
                        GovRegistrationNumber = regNumber,
                        Description = $"{name} - Government Community Hiring Centre",
                        VerificationStatus = VerificationStatus.Approved,
                        AutoApproveBookings = true, // CHC auto-approve by default
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        await context.SaveChangesAsync();

        // --- Seed Equipment ---
        await SeedEquipmentAsync(context);
    }

    private static async Task SeedEquipmentAsync(ApplicationDbContext context)
    {
        if (await context.Equipment.AnyAsync())
            return;

        var owners = await context.EquipmentOwners.ToListAsync();
        var categories = await context.EquipmentCategories.ToDictionaryAsync(c => c.CategoryName, c => c.CategoryId);

        if (owners.Count == 0 || categories.Count == 0) return;

        var equipmentList = new List<Equipment>();

        // Helper to pick owner
        Equipment CreateEquipment(int ownerIndex, string category, string name, string brand, string model, int year,
            decimal daily, decimal weekly, decimal deposit, string location, string village, string taluka, string district, string pincode)
        {
            var owner = owners[ownerIndex % owners.Count];
            return new Equipment
            {
                OwnerId = owner.OwnerId,
                CategoryId = categories[category],
                EquipmentName = name, Brand = brand, Model = model, ManufacturingYear = year,
                Description = $"{brand} {model} {name} - well maintained, powerful, fuel-efficient and certified for heavy agricultural operations.",
                DailyRate = daily, WeeklyRate = weekly, SecurityDeposit = deposit,
                Location = location, Village = village, Taluka = taluka, District = district,
                State = "Maharashtra", Pincode = pincode,
                AvailabilityStatus = AvailabilityStatus.Available,
                VerificationStatus = VerificationStatus.Approved,
                CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
            };
        }

        // --- Tractors (5) ---
        // All private equipment is assigned to owner1 (Prakash Kulkarni) for seamless single-login demo approvals
        equipmentList.Add(CreateEquipment(0, "Tractor", "Mahindra 575 DI", "Mahindra", "575 DI", 2022, 1800, 10000, 7000, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(0, "Tractor", "Swaraj 744 FE", "Swaraj", "744 FE", 2021, 2000, 12000, 8000, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(0, "Tractor", "John Deere 5310", "John Deere", "5310", 2023, 2500, 15000, 10000, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(3, "Tractor", "TAFE 45 DI", "TAFE", "45 DI", 2020, 1500, 8500, 5000, "Haveli", "Shivajinagar", "Haveli", "Pune", "411005"));
        equipmentList.Add(CreateEquipment(4, "Tractor", "Sonalika DI 60", "Sonalika", "DI 60", 2022, 2200, 13000, 9000, "Nashik Road", "Nashik Road", "Nashik", "Nashik", "422101"));

        // --- Harvesters (3) ---
        equipmentList.Add(CreateEquipment(0, "Harvester", "Preet 987", "Preet", "987", 2021, 4000, 24000, 15000, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(0, "Harvester", "Kartar 4000", "Kartar", "4000", 2022, 4500, 27000, 18000, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(3, "Harvester", "Dasmesh 9100", "Dasmesh", "9100", 2023, 5000, 30000, 20000, "Haveli", "Shivajinagar", "Haveli", "Pune", "411005"));

        // --- Rotavators (3) ---
        equipmentList.Add(CreateEquipment(0, "Rotavator", "Shaktiman Regular", "Shaktiman", "Regular 5ft", 2022, 1000, 6000, 4000, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(0, "Rotavator", "Fieldking FKRTM", "Fieldking", "FKRTM 150", 2021, 1200, 7000, 4500, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(4, "Rotavator", "Maschio Gaspardo", "Maschio", "C 205", 2023, 1500, 9000, 5000, "Nashik Road", "Nashik Road", "Nashik", "Nashik", "422101"));

        // --- Seed Drills (3) ---
        equipmentList.Add(CreateEquipment(0, "Seed Drill", "Mahindra Seed Drill", "Mahindra", "SD 9", 2022, 800, 5000, 3000, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(3, "Seed Drill", "Landforce Multi Drill", "Landforce", "Multi 11", 2021, 1000, 6000, 3500, "Haveli", "Shivajinagar", "Haveli", "Pune", "411005"));
        equipmentList.Add(CreateEquipment(0, "Seed Drill", "Khhedut SD-9", "Khhedut", "SD-9", 2023, 1200, 7000, 4000, "Baramati", "Baramati", "Baramati", "Pune", "413102"));

        // --- Sprayers (3) ---
        equipmentList.Add(CreateEquipment(0, "Sprayer", "Aspee HTP Power", "Aspee", "HTP 768", 2022, 500, 3000, 2000, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(4, "Sprayer", "Taishan Battery Sprayer", "Taishan", "TS-16L", 2023, 400, 2500, 1500, "Nashik Road", "Nashik Road", "Nashik", "Nashik", "422101"));
        equipmentList.Add(CreateEquipment(0, "Sprayer", "Neptune Power Sprayer", "Neptune", "NF-999", 2021, 600, 3500, 2500, "Baramati", "Baramati", "Baramati", "Pune", "413102"));

        // --- Cultivators (2) ---
        equipmentList.Add(CreateEquipment(0, "Cultivator", "Fieldking Cultivator", "Fieldking", "FK 9T", 2022, 900, 5500, 3500, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(3, "Cultivator", "Lemken Cultivator", "Lemken", "Thorit 8", 2023, 1200, 7500, 4000, "Haveli", "Shivajinagar", "Haveli", "Pune", "411005"));

        // --- Water Pumps (2) ---
        equipmentList.Add(CreateEquipment(0, "Water Pump", "Kirloskar 5HP Pump", "Kirloskar", "KDS-522", 2022, 600, 3500, 2500, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(4, "Water Pump", "Crompton 3HP Pump", "Crompton", "STCW", 2021, 500, 3000, 2000, "Nashik Road", "Nashik Road", "Nashik", "Nashik", "422101"));

        // --- Threshers (2) ---
        equipmentList.Add(CreateEquipment(0, "Thresher", "Rajkumar Thresher", "Rajkumar", "RK-1200", 2022, 1500, 9000, 5000, "Baramati", "Baramati", "Baramati", "Pune", "413102"));
        equipmentList.Add(CreateEquipment(3, "Thresher", "Amar Multi Crop", "Amar", "MC-800", 2023, 1800, 11000, 6000, "Haveli", "Shivajinagar", "Haveli", "Pune", "411005"));

        context.Equipment.AddRange(equipmentList);
        await context.SaveChangesAsync();
    }

    private static async Task SeedBookingsAndReviewsAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        if (await context.Bookings.AnyAsync())
            return;

        var farmer1 = await userManager.FindByEmailAsync("farmer1@example.com");
        var farmer2 = await userManager.FindByEmailAsync("farmer2@example.com");
        var farmer3 = await userManager.FindByEmailAsync("farmer3@example.com");
        var equipmentList = await context.Equipment.Take(5).ToListAsync();

        if (farmer1 == null || farmer2 == null || farmer3 == null || equipmentList.Count < 3)
            return;

        // Booking 1: Completed with Payment & Review
        var eq1 = equipmentList[0];
        var booking1 = new Booking
        {
            EquipmentId = eq1.EquipmentId,
            FarmerId = farmer1.Id,
            OwnerId = eq1.OwnerId,
            BookingCode = "AGR-2026-000001",
            StartDate = DateTime.UtcNow.AddDays(-10),
            EndDate = DateTime.UtcNow.AddDays(-7),
            NumberOfDays = 4,
            DailyRate = eq1.DailyRate,
            SubTotal = 4 * eq1.DailyRate,
            SecurityDeposit = eq1.SecurityDeposit,
            TotalAmount = (4 * eq1.DailyRate) + eq1.SecurityDeposit,
            Status = BookingStatus.Completed,
            PickupDate = DateTime.UtcNow.AddDays(-10),
            ReturnDate = DateTime.UtcNow.AddDays(-7),
            EquipmentConditionOnReturn = "Excellent condition, cleaned and refueled.",
            CreatedAt = DateTime.UtcNow.AddDays(-12),
            UpdatedAt = DateTime.UtcNow.AddDays(-7)
        };
        context.Bookings.Add(booking1);
        await context.SaveChangesAsync();

        // Payment for Booking 1
        var payment1 = new Payment
        {
            BookingId = booking1.BookingId,
            UserId = farmer1.Id,
            Amount = booking1.TotalAmount,
            PaymentMethod = "UPI",
            TransactionId = "TXN-20260815-UPI001",
            PaymentStatus = PaymentStatus.Successful,
            PaymentDate = DateTime.UtcNow.AddDays(-11),
            CreatedAt = DateTime.UtcNow.AddDays(-11)
        };
        context.Payments.Add(payment1);

        // Review for Booking 1
        var review1 = new Review
        {
            BookingId = booking1.BookingId,
            EquipmentId = eq1.EquipmentId,
            UserId = farmer1.Id,
            Rating = 5,
            ReviewText = $"{eq1.EquipmentName} worked exceptionally well during our harvest. Fuel efficiency was great and the owner was very cooperative.",
            IsApproved = true,
            CreatedAt = DateTime.UtcNow.AddDays(-6)
        };
        context.Reviews.Add(review1);

        // Booking 2: Completed with Payment & Review
        var eq2 = equipmentList[1];
        var booking2 = new Booking
        {
            EquipmentId = eq2.EquipmentId,
            FarmerId = farmer2.Id,
            OwnerId = eq2.OwnerId,
            BookingCode = "AGR-2026-000002",
            StartDate = DateTime.UtcNow.AddDays(-5),
            EndDate = DateTime.UtcNow.AddDays(-3),
            NumberOfDays = 3,
            DailyRate = eq2.DailyRate,
            SubTotal = 3 * eq2.DailyRate,
            SecurityDeposit = eq2.SecurityDeposit,
            TotalAmount = (3 * eq2.DailyRate) + eq2.SecurityDeposit,
            Status = BookingStatus.Completed,
            PickupDate = DateTime.UtcNow.AddDays(-5),
            ReturnDate = DateTime.UtcNow.AddDays(-3),
            EquipmentConditionOnReturn = "Good working condition.",
            CreatedAt = DateTime.UtcNow.AddDays(-7),
            UpdatedAt = DateTime.UtcNow.AddDays(-3)
        };
        context.Bookings.Add(booking2);
        await context.SaveChangesAsync();

        var payment2 = new Payment
        {
            BookingId = booking2.BookingId,
            UserId = farmer2.Id,
            Amount = booking2.TotalAmount,
            PaymentMethod = "DebitCard",
            TransactionId = "TXN-20260818-DC002",
            PaymentStatus = PaymentStatus.Successful,
            PaymentDate = DateTime.UtcNow.AddDays(-6),
            CreatedAt = DateTime.UtcNow.AddDays(-6)
        };
        context.Payments.Add(payment2);

        var review2 = new Review
        {
            BookingId = booking2.BookingId,
            EquipmentId = eq2.EquipmentId,
            UserId = farmer2.Id,
            Rating = 5,
            ReviewText = "Smooth booking and handover process. The machine cut our field preparation time in half.",
            IsApproved = true,
            CreatedAt = DateTime.UtcNow.AddDays(-2)
        };
        context.Reviews.Add(review2);

        // Booking 3: Confirmed (Paid, ready for pickup with QR pass)
        var eq3 = equipmentList[2];
        var booking3 = new Booking
        {
            EquipmentId = eq3.EquipmentId,
            FarmerId = farmer3.Id,
            OwnerId = eq3.OwnerId,
            BookingCode = "AGR-2026-000003",
            StartDate = DateTime.UtcNow.AddDays(1),
            EndDate = DateTime.UtcNow.AddDays(3),
            NumberOfDays = 3,
            DailyRate = eq3.DailyRate,
            SubTotal = 3 * eq3.DailyRate,
            SecurityDeposit = eq3.SecurityDeposit,
            TotalAmount = (3 * eq3.DailyRate) + eq3.SecurityDeposit,
            Status = BookingStatus.Confirmed,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow
        };
        context.Bookings.Add(booking3);
        await context.SaveChangesAsync();

        var payment3 = new Payment
        {
            BookingId = booking3.BookingId,
            UserId = farmer3.Id,
            Amount = booking3.TotalAmount,
            PaymentMethod = "UPI",
            TransactionId = "TXN-20260822-UPI003",
            PaymentStatus = PaymentStatus.Successful,
            PaymentDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        context.Payments.Add(payment3);

        await context.SaveChangesAsync();
    }
}

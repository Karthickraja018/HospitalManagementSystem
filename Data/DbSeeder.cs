using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Data;

public static class DbSeeder
{
    private const string AdminEmail = "admin@axivora.com";
    private const string AdminPassword = "Admin@123";

    public static async Task SeedAsync(AppDbContext db)
    {
        await SeedRolesAsync(db);
        await SeedAppointmentStatusesAsync(db);
        await SeedICDCodesAsync(db);
        await SeedMedicinesAsync(db);
        await SeedLabTestsAsync(db);
        await SeedDepartmentsAsync(db);
        await SeedAdminAsync(db);
    }

    private static async Task SeedRolesAsync(AppDbContext db)
    {
        var roleNames = new[] { "Admin", "Doctor", "Patient" };

        foreach (var name in roleNames)
        {
            if (!await db.Roles.AnyAsync(r => r.RoleName == name))
                db.Roles.Add(new Role { RoleName = name });
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedAppointmentStatusesAsync(AppDbContext db)
    {
        var statuses = new[] { "Scheduled", "Checked-In", "Completed", "Cancelled" };
        foreach (var s in statuses)
        {
            if (!await db.AppointmentStatuses.AnyAsync(x => x.StatusName == s))
                db.AppointmentStatuses.Add(new AppointmentStatus { StatusName = s });
        }
        await db.SaveChangesAsync();
    }

    private static async Task SeedICDCodesAsync(AppDbContext db)
    {
        var codes = new[] {
            new ICDCode { Code = "R51", Description = "Headache" },
            new ICDCode { Code = "J06.9", Description = "Acute upper respiratory infection, unspecified" },
            new ICDCode { Code = "E11.9", Description = "Type 2 diabetes mellitus without complications" },
            new ICDCode { Code = "I10", Description = "Essential (primary) hypertension" }
        };

        foreach (var c in codes)
        {
            if (!await db.ICDCodes.AnyAsync(x => x.Code == c.Code))
                db.ICDCodes.Add(c);
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedMedicinesAsync(AppDbContext db)
    {
        var meds = new[] {
            new Medicine { MedicineName = "Paracetamol" },
            new Medicine { MedicineName = "Amoxicillin" },
            new Medicine { MedicineName = "Aspirin" },
            new Medicine { MedicineName = "Ibuprofen" }
        };

        foreach (var m in meds)
        {
            if (!await db.Medicines.AnyAsync(x => x.MedicineName == m.MedicineName))
                db.Medicines.Add(m);
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedLabTestsAsync(AppDbContext db)
    {
        var tests = new[] {
            new LabTest { TestName = "Complete Blood Count (CBC)" },
            new LabTest { TestName = "C-Reactive Protein (CRP)" },
            new LabTest { TestName = "Blood Glucose" },
            new LabTest { TestName = "Lipid Profile" }
        };

        foreach (var t in tests)
        {
            if (!await db.LabTests.AnyAsync(x => x.TestName == t.TestName))
                db.LabTests.Add(t);
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedDepartmentsAsync(AppDbContext db)
    {
        var deps = new[] { "General Medicine", "Cardiology", "Pediatrics", "Emergency" };
        foreach (var d in deps)
        {
            if (!await db.Departments.AnyAsync(x => x.DepartmentName == d))
                db.Departments.Add(new Department { DepartmentName = d });
        }
        await db.SaveChangesAsync();
    }

    private static async Task SeedAdminAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync(u => u.Email == AdminEmail))
            return;

        var adminRole = await db.Roles.FirstAsync(r => r.RoleName == "Admin");

        var admin = new User
        {
            Email = AdminEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(AdminPassword),
            IsActive = true
        };

        db.Users.Add(admin);
        await db.SaveChangesAsync();

        db.UserRoles.Add(new UserRole { UserId = admin.UserId, RoleId = adminRole.RoleId });
        await db.SaveChangesAsync();
    }
}

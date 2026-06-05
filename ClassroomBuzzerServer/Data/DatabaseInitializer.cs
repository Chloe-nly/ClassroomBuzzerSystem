using ClassroomBuzzerServer.Models;
using Microsoft.EntityFrameworkCore;

namespace ClassroomBuzzerServer.Data;

internal static class DatabaseInitializer
{
    public static void Initialize()
    {
        using BuzzerDbContext db = new();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        if (!db.UserAccounts.Any(u => u.Role == "Teacher" && u.UserNo == "teacher001"))
        {
            db.UserAccounts.Add(new UserAccount
            {
                Role = "Teacher",
                UserNo = "teacher001",
                UserName = "牛蕾媛",
                Password = "123456",
                TotalScore = 0
            });
            db.SaveChanges();
        }
    }
}

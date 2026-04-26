using BCrypt.Net;
using DocumentManagement.Features.Data;
using DocumentManagement.Features.Data.Models;

namespace DocumentManagement.Features.Helpers;

public static class DbInitializer
{
    public static async Task Initialize(AppDbContext context)
    {
        // Ensure database is created
        context.Database.EnsureCreated();

        // Check if data already exists
        if (context.Users.Any() || context.DocumentTypes.Any() || context.Categories.Any())
        {
            return; // Database has been seeded
        }

        // Seed Document Types
        var documentTypes = new List<DocumentType>
        {
            new() { Name = "PDF", Description = "PDF Documents", Icon = "PictureAsPdf", Color = "#F44336" },
            new() { Name = "Word", Description = "Microsoft Word Documents", Icon = "Description", Color = "#2196F3" },
            new() { Name = "Excel", Description = "Microsoft Excel Spreadsheets", Icon = "TableChart", Color = "#4CAF50" },
            new() { Name = "PowerPoint", Description = "Microsoft PowerPoint Presentations", Icon = "Slideshow", Color = "#FF9800" },
            new() { Name = "Text", Description = "Plain Text Files", Icon = "TextSnippet", Color = "#9E9E9E" },
            new() { Name = "Image", Description = "Image Files", Icon = "Image", Color = "#9C27B0" }
        };
        context.DocumentTypes.AddRange(documentTypes);
        await context.SaveChangesAsync();

        // Seed Categories
        var categories = new List<Category>
        {
            new() { Name = "Contracts", Description = "Legal contracts and agreements", Icon = "Gavel", Color = "#1976D2" },
            new() { Name = "Reports", Description = "Business reports and analytics", Icon = "Assessment", Color = "#388E3C" },
            new() { Name = "Invoices", Description = "Financial invoices and receipts", Icon = "Receipt", Color = "#F57C00" },
            new() { Name = "Policies", Description = "Company policies and procedures", Icon = "Policy", Color = "#7B1FA2" },
            new() { Name = "Marketing", Description = "Marketing materials and campaigns", Icon = "Campaign", Color = "#C2185B" }
        };
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        // Seed Users
        var users = new List<User>
        {
            new() 
            { 
                Username = "admin", 
                Email = "admin@example.com", 
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                FirstName = "Admin",
                LastName = "User",
                IsActive = true
            },
            new() 
            { 
                Username = "john.doe", 
                Email = "john@example.com", 
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                FirstName = "John",
                LastName = "Doe",
                IsActive = true
            },
            new() 
            { 
                Username = "jane.smith", 
                Email = "jane@example.com", 
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                FirstName = "Jane",
                LastName = "Smith",
                IsActive = true
            }
        };
        context.Users.AddRange(users);
        await context.SaveChangesAsync();
    }
}

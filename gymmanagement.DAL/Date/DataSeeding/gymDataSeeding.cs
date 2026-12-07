using gymmanagement.DAL.Date.DbcontextS;
using gymmanagement.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Date.DataSeeding
{
    public static class gymDataSeeding
    {

        public static async Task SeedAsync(Dbcontext_gym dbContext, string seedFilesPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<plan>("plans.json", seedFilesPath);
                    if (plans.Count > 0)
                    {
                        dbContext.plans.AddRange(plans);
                        logger.LogInformation("Seeded {Count} Successfully  plans.", plans.Count);
                    }
                }

                if (dbContext.ChangeTracker.HasChanges())
                    await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym data seeding failed.");
                throw;
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string fileName, string FolderPath)
        {

            var filePath = Path.Combine(FolderPath, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed data file not found: {filePath}");

            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
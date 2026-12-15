using GymDemo01.Contexts;
using GymDemo01.Entities;
using System.Text.Json;
using static System.Net.WebRequestMethods;
using File = System.IO.File;

namespace GymSystemDemo.DataSeeding
{
    public static class GymDataSeeding
    {
        // DataSeeding Method Parm
        // 1- Database Connection 
        // 2- El SeedPath Elmakan Ely bkr2 Mno EL Path Bta3 El File Bta3y ,
        // 3- Cancellation Token

        // It's Mission Was Load Data From The JSON File And Insert It Into The Database.
        public static async Task SeedAsync(GymDbContext dbContext , string seedPath , CancellationToken ct = default) 
        {
            // The Seed Was Checking In Only One Case => If Table 'Plan' Was Emptyyyy
            if (!dbContext.Plans.Any())
            {

            try 
            {
                // Load Data From JSON
                var plans = LoadDataFromJson<Plan>("plans.json", seedPath);

                dbContext.AddRange(plans);
                await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            
            }

        }

        // Load Data From JSON
        public static IEnumerable<T> LoadDataFromJson<T>(string fileName , string folderPath)
        {
            // C: \Users\RTX\Desktop\Route\ProjectMVC\GymSystem06\GymDemo01\wwwroot\Files\plans.json
            var filePath = Path.Combine(folderPath, fileName);

            // If The File Not Exist 
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Seeding Failed");
            }

            // If the File Exist , Read The Data From It
            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Convert The JSON Data To The List Of T [Collection]
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];

        }
    }
}

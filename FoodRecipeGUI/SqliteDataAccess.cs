using Dapper;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace FoodRecipeGUI
{
    public class SqliteDataAccess
    {
        
        private static string LoadConnectionString()
        {
            return "Data Source=FoodDB.db;";
        }

        public static void InitializeDatabase()
        {
            using (IDbConnection cnn = new SqliteConnection(LoadConnectionString()))
            {
                cnn.Execute(@"CREATE TABLE IF NOT EXISTS Viands (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Region TEXT NOT NULL,
                    RecipeInstructions TEXT,
                    VideoLink TEXT
                );");

                    if (cnn.Query<int>("SELECT COUNT(*) FROM Viands;").First().Equals(0))
                    {
                        var viandsToInsert = new List<Viand>
                        {
                            new Viand("Adobo", "Luzon", "Meat: 1 lb Chicken (thighs/drumsticks) and 1 lb Pork (belly/shoulder)Liquids: $1/2$ cup Soy Sauce, $1/3$ cup White Vinegar (Cane Vinegar)Aromatics/Seasoning: 1 head Garlic (crushed), 1 tbsp Black Peppercorns (whole), 3–4 Bay Leaves.Optional: Water for simmering.", "https://youtu.be/e0Yjljw2awA"),
                            new Viand("Sinigang", "Luzon", "Meat: 2 lbs Pork Belly or Ribs, cut into cubes.\n\nSour Agent: 1 packet (22g) Tamarind Soup Mix (Sinigang Mix) OR fresh tamarind pods.\n\nVegetables: 1 large Tomato (quartered), 1 large Onion (quartered), long green chilies (Siling Haba), Taro root (Gabi, cut into pieces), Radish (Labanos), Snake Beans (Sitaw), and Water Spinach (Kangkong).\n\nSeasoning: Fish Sauce (Patis) and water.", "https://youtu.be/Vuk3wly8mxQ"),
                            new Viand("La Paz Batchoy", "Visayas", "Broth: Beef bones or pork bones, Water.\n\nMeat/Toppings: Pork offal (liver, kidney, spleen), Pork meat (cubed), Shrimp, Chicharon (crushed pork cracklings).\n\nNoodles: Fresh Miki noodles (round egg noodles).\n\nAromatics: Garlic (minced), Ginger, Shrimp paste (Guinamos), Fish Sauce, Salt, and Pepper.", "https://youtu.be/we4_J9iB3HQ"),
                            new Viand("Piaparan", "Mindanao", "Meat: 1 whole Chicken, cut into serving pieces.\n\nLiquid: 1 cup thick Coconut Milk (or Coconut Cream).\n\nSpice Paste (Pamapa): Turmeric, Ginger, Onion, Lemongrass, Garlic, and plenty of chili peppers.\n\nColoring Agent: Burnt Coconut Meat (cooked over fire until blackened and then pounded into a paste).", "https://youtu.be/TVNqA2n7zho"),
                            new Viand("Kare-Kare", "Luzon", "Meat: 1 lb Oxtail (cut into chunks), 1/2 lb Tripe (optional), 1/2 lb Pork Hock (optional).\n\nVegetables: Banana Blossoms (Puso ng Saging), Eggplant (Talong), String Beans (Sitaw), and Bok Choy or Pechay.\n\nSauce: Ground Roasted Peanuts or Peanut Butter, Annatto Seeds (Achuete) for coloring, Garlic, Onion, and Beef Broth or Water.\n\nSeasoning: Fish Sauce (Patis) and Salt.", "https://youtu.be/3bX2Z5bV6jY"),
                        };

                   
                    cnn.Execute(@"
                        INSERT INTO Viands (Name, Region, RecipeInstructions, VideoLink)
                        VALUES (@Name, @Region, @RecipeInstructions, @VideoLink)", viandsToInsert);
                }
            }        }
    
        public static List<string> GetRegions()
        {
            using (IDbConnection cnn = new SqliteConnection(LoadConnectionString()))
            {
                return cnn.Query<string>("SELECT DISTINCT Region FROM Viands ORDER BY Region;").ToList();
            }
        }

        public static List<Viand> GetViandsByRegion(string region)
        {
            using (IDbConnection cnn = new SqliteConnection(LoadConnectionString()))
            {
                return cnn.Query<Viand>("SELECT * FROM Viands WHERE Region = @Region;", new { Region = region }).ToList();
            }
        }
    }
}
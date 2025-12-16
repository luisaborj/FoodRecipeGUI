using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodRecipeGUI
{
    public class Viand
    {
        
        public int Id { get; set; }
        public string Name { get; set; }
        public string Region { get; set; }
        public string RecipeInstructions { get; set; }
        public string VideoLink { get; set; }

        public Viand() { }


        public Viand(string name, string region, string recipeInstructions, string videoLink)
        {
            Name = name;
            Region = region;
            RecipeInstructions = recipeInstructions;
            VideoLink = videoLink;
        }
    }
}
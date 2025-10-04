using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeShared
{
    public class Response
    {
        public List<Recipe> Recipes { get; set; } = new List<Recipe>();
    }
}

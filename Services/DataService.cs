class DataService
{
    public List<string> GetData()
    {
        return new List<string> { "Product 1", "Product 2", "Product 3" };
    }

    private List<Recipe> recipes = new List<Recipe>
    {
        new Recipe { Id = 1, Name = "Spaghetti Bolognese", Description = "A classic Italian pasta dish with rich meat sauce." },
        new Recipe { Id = 2, Name = "Chicken Curry", Description = "A flavorful curry made with tender chicken pieces and aromatic spices." },
        new Recipe { Id = 3, Name = "Vegetable Stir-Fry", Description = "A quick and healthy stir-fry with a variety of fresh vegetables." }
    };
    public List<Recipe> GetRecipes() => recipes;

    public Recipe GetRecipeById(int id) => recipes.FirstOrDefault(r => r.Id == id);

    public void AddRecipe(Recipe recipe)
    {
        recipe.Id = recipes.Count + 1;
        recipes.Add(recipe);
    }
}
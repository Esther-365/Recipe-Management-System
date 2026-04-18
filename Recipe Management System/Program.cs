// See https://aka.ms/new-console-template for more information
using System;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;

enum Operations 
{ 
    Search,
    Filter,
    Sortbyname,
    Sortbycategory,
    Add,
    ViewAll,
    Displaybyfield,
    Present,
    Remove,
    Savetofile,
    Loadfromfile
}
public class Recipe 
{
    public string Name { get; set; }
    public string Category { get; set; }
    public List<string> Steps { get; set; }
    public List<string> Ingredients { get; set; }

    public Recipe(string name, string category, List<string> steps, List<string> ingredients)
    { 
        this.Name = name;
        this.Category = category;
        this.Steps = steps;
        this.Ingredients = ingredients;
    }
}

public class RecipeManager
{
    public List<Recipe> RecipeBook { get; set; } = new List<Recipe>();

    public void SaveToFile(string filename)
    {
        List<Recipe> recipesz = new List<Recipe>();
        try
        {
            if (File.Exists(filename)) 
            {
                string existingJson = File.ReadAllText(filename);
                if (!string.IsNullOrWhiteSpace(existingJson)) 
                {
                    recipesz = JsonSerializer.Deserialize<List<Recipe>>(existingJson) ?? new List<Recipe>();
                }
                recipesz.AddRange(RecipeBook);
            }
            else 
            {
                recipesz = RecipeBook;
            }
            string json = JsonSerializer.Serialize(recipesz, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filename, json);
            Console.WriteLine("Recipes saved to file successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving to file: {ex.Message}");
        }
    }

    public void LoadFromFile(string filename)
    {
        try
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine("File not found.");
                return;
            }

            string json = File.ReadAllText(filename);
            if (string.IsNullOrWhiteSpace(json))
            {
                Console.WriteLine("File is empty.");
                return;
            }

            var loaded = JsonSerializer.Deserialize<List<Recipe>>(json);
            if (loaded == null || !loaded.Any())
            {
                Console.WriteLine("No recipes found in file.");
                return;
            }

            int added = 0;
            int skipped = 0;
            foreach (var r in loaded)
            {
                if (RecipeBook.Any(existing => existing.Name.Equals(r.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    skipped++;
                    continue;
                }

                RecipeBook.Add(r);
                added++;
            }

            Console.WriteLine($"{added} recipes loaded, {skipped} skipped (duplicates).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading from file: {ex.Message}");
        }
    }


    public string AddRecipe(Recipe recipe) 
    {
        RecipeBook.Add(recipe);
        return "Recipe added successfully.";
    }

    public string RemoveRecipe(string name) 
    {
        var result = RecipeBook.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (result == null) 
        {
            return "Recipe not found.";
        }
        RecipeBook.Remove(result);
        return "Recipe removed successfully.";
    }

    public void SearchByName(string name) 
    {
        var result = RecipeBook.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (result != null) 
        {
            Console.WriteLine($"Name: {result.Name}, Category: {result.Category}\nSteps: {string.Join(", ", result.Steps)} \nIngredients: {string.Join(',',result.Ingredients)}");
        }
        else 
        {
            Console.WriteLine("No recipes found with that name.");
        }
    }
    public void FilterByCategory(string category) 
    {
        var result = RecipeBook.Where(r => r.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        if (result.Any())
        {
            foreach (var recipe in result)
            {
                Console.WriteLine($"Name: {recipe.Name}, Category: {recipe.Category}");
            }
        }
        else
        {
            Console.WriteLine("No recipes found in that category.");
        }
    }
    public void Exists(string name) 
    {
        var result = RecipeBook.Any(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (result) 
        {
            Console.WriteLine("Recipe exists in the recipe book.\nDo you want to display it (y/n):");
            if (Console.ReadLine()?[0].ToString().ToLower() == "y") 
            {
                SearchByName(name);
            }
            
        }
        else 
        {
            Console.WriteLine("Recipe does not exist in the recipe book.");
        }
    }

    public void SortByName() 
    {
        if (!RecipeBook.Any()) 
        {
            Console.WriteLine("No recipes to sort.");
            return;
        }
        var sortedRecipes = RecipeBook.OrderBy(r => r.Name).ToList();
        foreach (var recipe in sortedRecipes) 
        {
            Console.WriteLine($"Name: {recipe.Name}, Category: {recipe.Category}");
        }
    }

    public void SortByCategory() 
    {
        if (!RecipeBook.Any())
        {
            Console.WriteLine("No recipes to sort.");
            return;
        }
        var sortedRecipes = RecipeBook.OrderBy(r => r.Category).ToList();
        foreach (var recipe in sortedRecipes)
        {
            Console.WriteLine($"Name: {recipe.Name}, Category: {recipe.Category}");
        }
    }

    public void ViewAll() 
    {
        if (!RecipeBook.Any())
        {
            Console.WriteLine("No recipes to display.");
            return;
        }
        foreach (var recipe in RecipeBook) 
        {
            Console.WriteLine($"Name: {recipe.Name}, Category: {recipe.Category}\nSteps: {string.Join(", ", recipe.Steps)} \nIngredients: {string.Join(',', recipe.Ingredients)}");
        }
    }

    public void DisplayByField(string field) 
    {
        if (!RecipeBook.Any())
        {
            Console.WriteLine("No recipes to display.");
            return;
        }
        switch (field.ToLower()) 
        {
            case "name":
                var result_name = RecipeBook.GroupBy(r => r.Name[0].ToString().ToUpper());
                foreach (var group in result_name)
                {
                    Console.WriteLine($"Name: {group.Key}");
                    foreach (var recipe in group) 
                    {
                        Console.WriteLine($"  Category: {recipe.Category}\nIngredients: {string.Join(',', recipe.Ingredients)}");
                    }
                    //We use .Key because that's the value we grouped by.
                }
                break;
            case "category":
                var result_category = RecipeBook.GroupBy(r => r.Category);
                foreach (var group in result_category)
                {
                    Console.WriteLine($"Category: {group.Key}");
                    foreach (var recipe in group)
                    {
                        Console.WriteLine($"  Name: {recipe.Name}\nIngredients: {string.Join(',', recipe.Ingredients)}");
                    } 
                }
                break;
        
            default:
                Console.WriteLine("Invalid field. Please choose from name or category.");
                break;
        }
    }
}

public class  Program
{
    static void Main(string[] args) 
    {
        RecipeManager manager = new RecipeManager();
        Recipe pasta = new Recipe("Pasta", "Main Course", new List<string> { "Boil water", "Add pasta", "Cook for 10 minutes" }, new List<string> { "Pasta", "Water", "Salt" });
        manager.AddRecipe(pasta);

        while (true)
        {
            Console.WriteLine("Enter an operation(Search\nFilter\nSort by name\nSort by category\nAdd\nRemove\nView All\nDisplay by field\nPresent\nSave to file\nStop to leave menu):");
            string? input = Console.ReadLine();
            input = input?.Replace(" ", "");
            if (Enum.TryParse(input, true, out Operations result))
            {
                switch (result)
                {
                    case Operations.Search:
                        Console.WriteLine("Enter the name of the recipe to search:");
                        string? searchName = Console.ReadLine();
                        manager.SearchByName(searchName ?? string.Empty);
                        break;
                    case Operations.Filter:
                        Console.WriteLine("Enter the category to filter by:");
                        string? filterCategory = Console.ReadLine();
                        manager.FilterByCategory(filterCategory ?? string.Empty);
                        break;

                    case Operations.Sortbyname:
                        manager.SortByName();
                        break;

                    case Operations.Sortbycategory:
                        manager.SortByCategory();
                        break;

                    case Operations.Present:
                        Console.WriteLine("Enter recipe to check for: ");
                        string? recipeName = Console.ReadLine();
                        manager.Exists(recipeName ?? string.Empty);
                        break;
                    case Operations.Displaybyfield:
                        Console.WriteLine("Enter the field to display (name, category):");
                        string? field = Console.ReadLine();
                        manager.DisplayByField(field ?? string.Empty);
                        break;
                    case Operations.Remove:
                        Console.WriteLine("Enter the name of the recipe to remove:");
                        string? removeName = Console.ReadLine();
                        string removeResult = manager.RemoveRecipe(removeName ?? string.Empty);
                        Console.WriteLine(removeResult);
                        break;

                    case Operations.ViewAll:
                        manager.ViewAll();
                        break;

                    case Operations.Savetofile:
                        string basepath = Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName;
                        string filename = Path.Combine(basepath, "recipes.json");
                        manager.SaveToFile(filename);
                        break;

                    case Operations.Loadfromfile:
                        string basepath2 = Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName;
                        string filename2 = Path.Combine(basepath2, "recipes.json");
                        manager.LoadFromFile(filename2);
                        break;

                    case Operations.Add:
                        while (true)
                        {
                            Console.WriteLine("Enter recipe name:");
                            string? name = Console.ReadLine();
                            Console.WriteLine("Enter recipe category:");
                            string? category = Console.ReadLine(); ;
                            Console.WriteLine("Enter steps (comma separated):");
                            string? stepsInput = Console.ReadLine();
                            List<string> steps = stepsInput?.Split(',').Select(s => s.Trim()).ToList() ?? new List<string>();
                            Console.WriteLine("Enter ingredients (comma separated):");
                            string? ingredientsInput = Console.ReadLine();
                            List<string> ingredients = ingredientsInput?.Split(',').Select(i => i.Trim()).ToList() ?? new List<string>();
                            Recipe newRecipe = new Recipe(name ?? string.Empty, category ?? string.Empty, steps, ingredients);
                            manager.AddRecipe(newRecipe);
                            Console.WriteLine("Recipe added successfully. Do you want to add another recipe? (y/n)");
                            if (Console.ReadLine()?.Trim().ToLower() != "y")
                            {
                                break;
                            }
                        }
                        break;

                    default:
                        Console.WriteLine("Operation not implemented.");
                        break;

                }


            }
            else if (input?.ToLower() == "stop") 
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid operation. Please try again.");
            }
        }


    }
    
}

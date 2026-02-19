namespace MealWebApi.Resource
{
    public class MealResource
    {
        public const string BaseUrl = "https://www.themealdb.com/api/json/v1/1";

        public static string SearchByName(string name)
            => $"{BaseUrl}/search.php?s={name}";

        public static string LookupById(string id)
            => $"{BaseUrl}/lookup.php?i={id}";

        public static string FilterByCategory(string category)
            => $"{BaseUrl}/filter.php?c={category}";

        public static string FilterByArea(string area)
            => $"{BaseUrl}/filter.php?a={area}";

        public static string FilterByIngredient(string ingredient)
            => $"{BaseUrl}/filter.php?i={ingredient}";

        public static string GetCategories()
            => $"{BaseUrl}/categories.php";

        public static string GetAreas()
            => $"{BaseUrl}/list.php?a=list";

        public static string GetIngredients()
            => $"{BaseUrl}/list.php?i=list";

        public static string GetRandomMeal()
            => $"{BaseUrl}/random.php";
    }
}
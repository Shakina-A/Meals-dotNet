using MealWebApi.Model;
using MealWebApi.Resource;
using System.Text.Json;

namespace MealWebApi.Service
{

    public class MealService
    {
        private readonly HttpClient _httpClient;

        public MealService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Meal>?> SearchByName(string name)
        {
            var response = await _httpClient.GetFromJsonAsync<MealResponse>(
                MealResource.SearchByName(name));

            return response?.meals;
        }

        public async Task<List<Meal>?> FilterByCategory(string category)
        {
            var response = await _httpClient.GetFromJsonAsync<MealResponse>(
                MealResource.FilterByCategory(category));

            return response?.meals;
        }

        public async Task<List<Meal>?> FilterByArea(string area)
        {
            var response = await _httpClient.GetFromJsonAsync<MealResponse>(
                MealResource.FilterByArea(area));

            return response?.meals;
        }

        public async Task<List<Meal>?> LookupById(string id)
        {
            var response = await _httpClient.GetFromJsonAsync<MealResponse>(
                MealResource.LookupById(id));

            return response?.meals;
        }

        public async Task<List<Meal>?> FilterByIngredient(string ingredient)
        {
            var response = await _httpClient.GetFromJsonAsync<MealResponse>(
                MealResource.FilterByIngredient(ingredient));

            return response?.meals;
        }

        public async Task<List<Meal>?> GetCategories()
        {
            var response = await _httpClient.GetFromJsonAsync<MealResponse>(
                MealResource.GetCategories());

            return response?.meals;
        }

        public async Task<List<Meal>?> GetAreas()
        {
            var response = await _httpClient.GetFromJsonAsync<MealResponse>(
                MealResource.GetAreas());

            return response?.meals;
        }

        public async Task<List<Meal>?> GetIngredients()
        {
            var response = await _httpClient.GetFromJsonAsync<MealResponse>(
                MealResource.GetIngredients());

            return response?.meals;
        }

        public async Task<List<Meal>?> GetRandomMeal()
        {
            var response = await _httpClient.GetFromJsonAsync<MealResponse>(
                MealResource.GetRandomMeal());

            return response?.meals;
        }
    }
}
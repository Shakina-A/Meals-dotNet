using MealWebApi.Service;
using Microsoft.AspNetCore.Mvc;

namespace MealWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MealController : ControllerBase
    {
        private readonly MealService _mealService;

        public MealController(MealService mealService)
        {
            _mealService = mealService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string name)
        {
            var result = await _mealService.SearchByName(name);
            return Ok(result);
        }

        [HttpGet("category")]
        public async Task<IActionResult> Category(string category)
        {
            var result = await _mealService.FilterByCategory(category);
            return Ok(result);
        }

        [HttpGet("area")]
        public async Task<IActionResult> Area(string area)
        {
            var result = await _mealService.FilterByArea(area);
            return Ok(result);
        }

        [HttpGet("id")]
        public async Task<IActionResult> Lookup(string id)
        {
            var result = await _mealService.LookupById(id);
            return Ok(result);
        }

        [HttpGet("ingredient")]
        public async Task<IActionResult> Ingredient(string ingredient)
        {
            var result = await _mealService.FilterByIngredient(ingredient);
            return Ok(result);
        }

        [HttpGet("categories")]
        public async Task<IActionResult> Categories()
        {
            var result = await _mealService.GetCategories();
            return Ok(result);
        }

        [HttpGet("areas")]
        public async Task<IActionResult> Areas()
        {
            var result = await _mealService.GetAreas();
            return Ok(result);
        }

        [HttpGet("ingredients")]
        public async Task<IActionResult> Ingredients()
        {
            var result = await _mealService.GetIngredients();
            return Ok(result);
        }

        [HttpGet("random")]
        public async Task<IActionResult> Random()
        {
            var result = await _mealService.GetRandomMeal();
            return Ok(result);
        }
    }
}
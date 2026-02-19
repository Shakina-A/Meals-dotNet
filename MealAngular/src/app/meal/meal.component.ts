import { Component } from '@angular/core';
import { MealService } from '../meal.service';

@Component({
  selector: 'app-meal',
  templateUrl: './meal.component.html'
})
export class MealComponent {

  meals: any[] = [];
  name = '';
  category = '';
  area = '';
  ingredient = '';
  id = '';

  constructor(private mealService: MealService) {}

  search() {
    this.mealService.searchByName(this.name)
      .subscribe((data: any) => this.meals = data);
  }

  filterCategory() {
    this.mealService.filterByCategory(this.category)
      .subscribe((data: any) => this.meals = data);
  }

  filterArea() {
    this.mealService.filterByArea(this.area)
      .subscribe((data: any) => this.meals = data);
  }

  lookup() {
    this.mealService.lookupById(this.id)
      .subscribe((data: any) => this.meals = data || []);
   }

  filterIngredient() {
    this.mealService.filterByIngredient(this.ingredient)
      .subscribe((data: any) => this.meals = data || []);
  }

  randomMeal() {
    this.mealService.getRandomMeal()
      .subscribe((data: any) => this.meals = data || []);
  }
}
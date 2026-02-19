import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class MealService {

  private baseUrl = 'http://localhost:5172/api/meal';

  constructor(private http: HttpClient) {}

  searchByName(name: string) {
    return this.http.get(`${this.baseUrl}/search?name=${name}`);
  }

  filterByCategory(category: string) {
    return this.http.get(`${this.baseUrl}/category?category=${category}`);
  }

  filterByArea(area: string) {
    return this.http.get(`${this.baseUrl}/area?area=${area}`);
  }

  lookupById(id: string) {
  return this.http.get(`${this.baseUrl}/id?id=${id}`);
}

filterByIngredient(ingredient: string) {
  return this.http.get(`${this.baseUrl}/ingredient?ingredient=${ingredient}`);
}

getCategories() {
  return this.http.get(`${this.baseUrl}/categories`);
}

getAreas() {
  return this.http.get(`${this.baseUrl}/areas`);
}

getIngredients() {
  return this.http.get(`${this.baseUrl}/ingredients`);
}

getRandomMeal() {
  return this.http.get(`${this.baseUrl}/random`);
}
}
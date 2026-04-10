import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CategoryVm, InputCategoryVm } from '../models/category.model';
import { BASE_URL_API } from '../../../../app.config';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {

  constructor(private http: HttpClient) { }

  getAllCategories(): Observable<CategoryVm[]> {
    return this.http.get<CategoryVm[]>(`${BASE_URL_API}/Categories/get-all-categories`);
  }

  getCategoryById(id: number): Observable<CategoryVm> {
    return this.http.get<CategoryVm>(`${BASE_URL_API}/Categories/get-category-by-id/${id}`);
  }

  addCategory(category: InputCategoryVm): Observable<CategoryVm> {
    return this.http.post<CategoryVm>(`${BASE_URL_API}/Categories/add-new-category`, category);
  }

  updateCategory(id: number, category: InputCategoryVm): Observable<CategoryVm> {
    return this.http.put<CategoryVm>(`${BASE_URL_API}/Categories/update-category/${id}`, category);
  }

  deleteCategory(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL_API}/Categories/delete-category-by-id/${id}`);
  }
}

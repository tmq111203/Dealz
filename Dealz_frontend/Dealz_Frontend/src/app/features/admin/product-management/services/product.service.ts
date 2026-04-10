import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ProductVm, InputProductVm } from '../models/product.model';
import { BASE_URL_API } from '../../../../app.config';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  constructor(private http: HttpClient) { }

  getAllProducts(): Observable<ProductVm[]> {
    return this.http.get<ProductVm[]>(`${BASE_URL_API}/Products/get-all-products`);
  }
  getAllProductsBySeller(): Observable<ProductVm[]> {
    return this.http.get<ProductVm[]>(`${BASE_URL_API}/Products/get-all-products`);
  }

  getProductById(id: number): Observable<ProductVm> {
    return this.http.get<ProductVm>(`${BASE_URL_API}/Products/get-product-by-id/${id}`);
  }

  addNewProduct(product: InputProductVm): Observable<ProductVm> {
    return this.http.post<ProductVm>(`${BASE_URL_API}/Products/add-new-product`, product);
  }

  updateProduct(id: number, product: InputProductVm): Observable<ProductVm> {
    return this.http.put<ProductVm>(`${BASE_URL_API}/Products/update-product/${id}`, product);
  }

  deleteProduct(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL_API}/Products/delete-product-by-id/${id}`);
  }

}

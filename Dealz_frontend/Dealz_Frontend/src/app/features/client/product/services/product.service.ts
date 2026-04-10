import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BASE_URL_API } from '../../../../app.config';
import { Product } from '../models/product.model';
import { ProductReviewVm, InputProductReviewVm } from '../models/productReview.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  constructor(private http: HttpClient) { }
  
  getSubjects(): Observable<Product[]> {
    return this.http.get<Product[]>(`${BASE_URL_API}/Products/get-all-products`);
  }
  // Lọc sản phẩm
  filterProducts(filterRequest: any): Observable<{ products: Product[], totalPages: number }> {
    console.log('Gọi API với params:', filterRequest);
    return this.http.post<{ products: Product[], totalPages: number }>(`${BASE_URL_API}/Products/filter`, filterRequest);
  }
  newestProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(`${BASE_URL_API}/Products/get-newest-product`);
  }
  getProductById(id: number): Observable<Product> {
    return this.http.get<Product>(`${BASE_URL_API}/Products/get-product-by-id/${id}`);
  }
  getReviewsByProductId(productId: number): Observable<ProductReviewVm[]> {
    return this.http.get<ProductReviewVm[]>(`${BASE_URL_API}/ProductReviews/get-all-comment-by-productid/${productId}`);
  }

  addReview(review: InputProductReviewVm): Observable<InputProductReviewVm> {
    return this.http.post<ProductReviewVm>(`${BASE_URL_API}/ProductReviews/add-new-comment`, review);
  }
  getRecommendedProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(`${BASE_URL_API}/Products/recommendations`);
  }
  // discountedProducts(): Observable<Product[]> {
  //   return this.http.get<Product[]>(`${BASE_URL_API}/Products/get-discounted-product`);
  // }
}

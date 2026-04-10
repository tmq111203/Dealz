import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BASE_URL_API } from '../../../../app.config';
import { InputPromotionVm, PromotionVm } from '../model/promotion.model';

@Injectable({
  providedIn: 'root'
})
export class PromotionService {

  constructor(private http: HttpClient) { }

  getAllPromotions(): Observable<PromotionVm[]> {
    return this.http.get<PromotionVm[]>(`${BASE_URL_API}/Promotions/get-all-codes`);
  }

  getPromotionById(id: number): Observable<PromotionVm> {
    return this.http.get<PromotionVm>(`${BASE_URL_API}/Promotions/get-code-by-id/${id}`);
  }

  addPromotion(promotion: InputPromotionVm): Observable<PromotionVm> {
    return this.http.post<PromotionVm>(`${BASE_URL_API}/Promotions/add-new-code`, promotion);
  }

  updatePromotion(id: number, promotion: InputPromotionVm): Observable<PromotionVm> {
    return this.http.put<PromotionVm>(`${BASE_URL_API}/Promotions/update-code/${id}`, promotion);
  }

  deletePromotion(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL_API}/Promotions/delete-code-by-id/${id}`);
  }
}

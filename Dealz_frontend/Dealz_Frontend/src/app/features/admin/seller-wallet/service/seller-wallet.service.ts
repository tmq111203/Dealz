import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BASE_URL_API } from '../../../../app.config';
import { InputSellerWalletVm, SellerWalletVm } from '../model/sellerwallet.model';

@Injectable({
  providedIn: 'root'
})
export class SellerWalletService {

  constructor(private http: HttpClient) { }

  getAll(): Observable<SellerWalletVm[]> {
    return this.http.get<SellerWalletVm[]>(`${BASE_URL_API}/SellerWallets`);
  }

  getById(id: number): Observable<SellerWalletVm> {
    return this.http.get<SellerWalletVm>(`${BASE_URL_API}/SellerWallets/${id}`);
  }

  getBySellerId(): Observable<SellerWalletVm> {
    return this.http.get<SellerWalletVm>(`${BASE_URL_API}/SellerWallets/get-by-sellerid`);
  }

  create(input: InputSellerWalletVm): Observable<any> {
    return this.http.post(`${BASE_URL_API}/SellerWallets`, input);
  }

  update(id: number, input: InputSellerWalletVm): Observable<void> {
    return this.http.put<void>(`${BASE_URL_API}/SellerWallets/${id}`, input);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL_API}/SellerWallets/${id}`);
  }
  getBySellerIdAdmin(sellerId: number): Observable<SellerWalletVm> {
    return this.http.get<SellerWalletVm>(`${BASE_URL_API}/SellerWallets/get-by-sellerid-admin/${sellerId}`);
  }
}

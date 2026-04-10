import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BASE_URL_API } from '../../../app.config';
import { InputSellerBankInfoVm, SellerBankInfoVm } from './model/seller-bank-info.model';

@Injectable({
  providedIn: 'root'
})
export class SellerBankInfoService {

  constructor(private http: HttpClient) { }

  getAll(): Observable<SellerBankInfoVm[]> {
    return this.http.get<SellerBankInfoVm[]>(`${BASE_URL_API}/SellerBankInfos`);
  }

  getById(id: number): Observable<SellerBankInfoVm> {
    return this.http.get<SellerBankInfoVm>(`${BASE_URL_API}/SellerBankInfos/${id}`);
  }

  getBySellerId(): Observable<SellerBankInfoVm> {
    return this.http.get<SellerBankInfoVm>(`${BASE_URL_API}/SellerBankInfos/get-by-sellerid`);
  }

  getBySellerIdAdmin(sellerId: number): Observable<SellerBankInfoVm> {
    return this.http.get<SellerBankInfoVm>(`${BASE_URL_API}/SellerBankInfos/get-by-sellerid-admin/${sellerId}`);
  }

  create(input: InputSellerBankInfoVm): Observable<any> {
    return this.http.post(`${BASE_URL_API}/SellerBankInfos`, input);
  }

  update(id: number, input: InputSellerBankInfoVm): Observable<any> {
    return this.http.put(`${BASE_URL_API}/SellerBankInfos/${id}`, input);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${BASE_URL_API}/SellerBankInfos/${id}`);
  }
}

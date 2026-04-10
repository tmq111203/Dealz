import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BASE_URL_API } from '../../../../app.config';
import { InputWithdrawalRequestVm, WithdrawalRequestVm } from '../model/withdrawal-request.model';

@Injectable({
  providedIn: 'root'
})
export class WithdrawalRequestService {

  constructor(private http: HttpClient) { }

  getAll(): Observable<WithdrawalRequestVm[]> {
    return this.http.get<WithdrawalRequestVm[]>(`${BASE_URL_API}/WithdrawalRequests`);
  }

  getById(id: number): Observable<WithdrawalRequestVm> {
    return this.http.get<WithdrawalRequestVm>(`${BASE_URL_API}/WithdrawalRequests/${id}`);
  }

  create(data: InputWithdrawalRequestVm): Observable<any> {
    return this.http.post(`${BASE_URL_API}/WithdrawalRequests`, data);
  }

  update(id: number, data: InputWithdrawalRequestVm): Observable<any> {
    return this.http.put(`${BASE_URL_API}/WithdrawalRequests/${id}`, data);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${BASE_URL_API}/WithdrawalRequests/${id}`);
  }
}

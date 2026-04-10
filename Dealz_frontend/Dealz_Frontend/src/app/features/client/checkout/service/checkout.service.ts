import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, Observable, throwError } from 'rxjs';
import { BASE_URL_API } from '../../../../app.config';

@Injectable({
  providedIn: 'root'
})
export class CheckoutService {

  constructor(private http: HttpClient) { }
  createOrder(orderUserInfo: any): Observable<any> {
    console.log(orderUserInfo);

    return this.http.post(`${BASE_URL_API}/Orders/create`, orderUserInfo, {
      headers: new HttpHeaders({ 'Content-Type': 'application/json' }),
    }).pipe(
      catchError(error => {
        console.error('Error from API:', error); // Debug lỗi nếu xảy ra
        return throwError(() => new Error(error.message || 'Server Error'));
      })
    );
  }
}

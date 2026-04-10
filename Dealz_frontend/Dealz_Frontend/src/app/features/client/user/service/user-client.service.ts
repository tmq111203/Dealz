import { Injectable } from '@angular/core';
import { catchError, Observable, tap, throwError } from 'rxjs';
import { BASE_URL_API } from '../../../../app.config';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { AuthService } from '../../../auth/services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class UserClientService {

  constructor(private http: HttpClient, private authService: AuthService) { }
  // client
  getCurrentUser(): Observable<any> {
    const token = this.authService.getCookie('Authentication');
    const headers = new HttpHeaders({
      Authorization: `${token}`,
    });
    return this.http.get(`${BASE_URL_API}/Users/me`, {
      headers,
      withCredentials: true,
    });
  }
  changePassword(model: any): Observable<any> {
    const token = this.authService.getCookie('Authentication');
    const headers = new HttpHeaders({
      Authorization: `${token}`,
    });

    return this.http.post(`${BASE_URL_API}/Users/change-password`, model, {
      headers,
      withCredentials: true,
    });
  }
  getOrders(): Observable<any> {
    return this.http.get(`${BASE_URL_API}/Orders/user`)
  }

}

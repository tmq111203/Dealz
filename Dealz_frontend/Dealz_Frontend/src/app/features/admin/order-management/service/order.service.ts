import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BASE_URL_API } from '../../../../app.config';

@Injectable({
  providedIn: 'root'
})
export class OrderService {

  constructor(private http: HttpClient) { }
  // Lấy danh sách tất cả các Order
  // Lấy đơn hàng của user
  getOrdersByUser(userId: number): Observable<any[]> {
    return this.http.get<any[]>(`${BASE_URL_API}/Orders/user/${userId}`);
  }
  // Lấy đơn hàng của seller
  getOrdersBySeller(sellerId: number): Observable<any[]> {
    const params = new HttpParams().set('sellerId', sellerId.toString());
    return this.http.get<any[]>(`${BASE_URL_API}/Orders`, { params });
  }

  // Lấy chi tiết đơn hàng
  getOrderDetails(orderId: number): Observable<any[]> {
    return this.http.get<any[]>(`${BASE_URL_API}/Orders/details/${orderId}`);
  }

  // Xác nhận đơn hàng
  confirmOrderBySeller(orderId: number, sellerId: number): Observable<any> {
    return this.http.put(`${BASE_URL_API}/Orders/confirm-by-seller/${orderId}/seller/${sellerId}`, {}, { responseType: 'text' });
  }

  // Xác nhận vận chuyển
  confirmDelivery(orderId: number): Observable<any> {
    return this.http.post(`${BASE_URL_API}/order/${orderId}/deliver`, {});
  }

  // Hủy đơn hàng
  cancelOrderBySeller(orderId: number, sellerId: number): Observable<any> {
    return this.http.put(`${BASE_URL_API}/Orders/cancel-by-seller/${orderId}/seller/${sellerId}`, {}, { responseType: 'text' });
  }
  cancelOrderByCustomer(orderId: number, userId: number): Observable<any> {
    return this.http.put(`${BASE_URL_API}/Orders/cancel-by-customer/${orderId}/user/${userId}`, {});
  }
  updateOrderStatusBySeller(orderId: number, newStatus: string, sellerId: number): Observable<any> {
    const params = new HttpParams().set('newStatus', newStatus);
    return this.http.put(`${BASE_URL_API}/Orders/update-status/${orderId}/seller/${sellerId}`, {}, { params, responseType: 'text' });
  }
}

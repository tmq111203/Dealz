import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { catchError, Observable, tap, throwError } from 'rxjs';
import { BASE_URL_API } from '../../../../app.config';
import { AuthService } from '../../../auth/services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private token: string | null = null;
  constructor(private http: HttpClient, private authService: AuthService) { }

  // Phương thức lấy danh sách người dùng
  getUsers(currentPage: number, pageSize: number, searchKey?: string, lastActiveDays?: number): Observable<any> {
    const params: any = {
      pageNumber: currentPage,
      pageSize: pageSize,
    };

    // Thêm tham số tìm kiếm nếu có
    if (searchKey) {
      params.keySearch = searchKey;
    }
    console.log('Gọi API với params:', params);

    // Gửi yêu cầu HTTP với các tham số
    return this.http.get(`${BASE_URL_API}/Users`, { params });
  }

  // Phương thức lấy thông tin một người dùng theo ID
  getUserById(userId: string): Observable<any> {
    return this.http.get(`${BASE_URL_API}/Users/${userId}`);
  }

  // Phương thức thêm mới người dùng
  addUser(user: any): Observable<any> {
    return this.http.post(`${BASE_URL_API}/Users`, user);
  }

  // Phương thức cập nhật thông tin người dùng
  updateUser(id: number, user: any): Observable<any> {
    return this.http.put(`${BASE_URL_API}/Users/${id}`, user).pipe(
      catchError((error: HttpErrorResponse) => {
        console.error('Validation Errors:', error.error.errors);
        return throwError(() => error);
      })
    );
  }
  // Phương thức xóa người dùng
  deleteUserById(userId: number): Observable<any> {
    return this.http.delete(`${BASE_URL_API}/Users/${userId}`);
  }
  // Xóa người dùng theo danh sách ID
  deleteUsersByIdList(userIds: number[]): Observable<any> {
    return this.http.delete(`${BASE_URL_API}/Users/delete-users-by-id-list`, {
      body: userIds,
    });
  }
  // Lọc người dùng theo từ khóa tìm kiếm
  filterByKeySearch(query: string): Observable<any> {
    return this.http.get(`${BASE_URL_API}/Users/filter-search/${query}`);
  }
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

}

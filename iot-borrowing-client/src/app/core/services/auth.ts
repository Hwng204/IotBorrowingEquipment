import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${environment.apiUrl}/auth`;

  constructor(private http: HttpClient) { }

  // 1. Xử lý Đăng nhập & Lưu Token
  login(credentials: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, credentials).pipe(
      tap(response => {
        if (response && response.token) {
          // Lưu dữ liệu vào bộ nhớ duyệt web theo yêu cầu đề bài
          localStorage.setItem('token', response.token);
          localStorage.setItem('role', response.role);
          localStorage.setItem('fullName', response.fullName);
        }
      })
    );
  }

  // 2. Xử lý Đăng ký tài khoản mới
  register(userData: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/register`, userData);
  }

  // 3. Xử lý Đăng xuất
  logout(): void {
    localStorage.clear(); // Xóa sạch token khi thoát
  }
}
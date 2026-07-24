import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';

@Injectable({
    providedIn: 'root'
})
export class UserService {
    private apiUrl = `${environment.apiUrl}/users`;
    private borrowApiUrl = `${environment.apiUrl}/borrowrequests`; // Điều chỉnh endpoint thực tế của bạn nếu cần
    private penaltyApiUrl = `${environment.apiUrl}/penalties`;     // Điều chỉnh endpoint thực tế của bạn nếu cần

    constructor(private http: HttpClient) { }

    // Lấy danh sách người dùng phân trang + lọc tìm kiếm
    getUsers(pageNumber: number, pageSize: number, search?: string, role?: string): Observable<any> {
        let params = new HttpParams()
            .set('pageNumber', pageNumber.toString())
            .set('pageSize', pageSize.toString());

        if (search) params = params.set('search', search);
        if (role) params = params.set('role', role);

        return this.http.get<any>(this.apiUrl, { params });
    }

    // Lấy thông tin chi tiết một User theo ID (Chỉ Admin)
    getUserById(id: number): Observable<any> {
        return this.http.get<any>(`${this.apiUrl}/${id}`);
    }

    // Cập nhật thông tin User (Chỉ Admin)
    updateUser(id: number, userDto: any): Observable<any> {
        return this.http.put<any>(`${this.apiUrl}/${id}`, userDto);
    }

    // Lấy lịch sử mượn đồ của một sinh viên (Chỉ Staff)
    getBorrowHistoryByUserId(userId: number): Observable<any[]> {
        return this.http.get<any[]>(`${this.borrowApiUrl}/user/${userId}/history`);
    }

    // Lấy lịch sử phạt của một sinh viên (Chỉ Staff)
    getPenaltiesByUserId(userId: number): Observable<any[]> {
        return this.http.get<any[]>(`${this.penaltyApiUrl}/user/${userId}`);
    }
}
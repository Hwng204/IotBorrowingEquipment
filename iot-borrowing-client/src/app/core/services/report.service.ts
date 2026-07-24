import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ReportService {
  private apiUrl = `${environment.apiUrl}/Reports`;

  constructor(private http: HttpClient) { }

  getBorrowSummary(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/borrow-summary`);
  }

  getOverdue(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/overdue`);
  }

  getDashboardStats(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/dashboard-stats`);
  }

  getAdminDashboardStats(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/admin-dashboard`);
  }

  getStaffDashboardStats(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/staff-dashboard`);
  }
}

import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class BorrowRequestService {
  private apiUrl = `${environment.apiUrl}/BorrowRequests`;

  constructor(private http: HttpClient) { }

  create(data: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, data);
  }

  getMyRequests(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/my`);
  }

  getAll(statusFilter: string = ''): Observable<any[]> {
    let params: any = {};
    if (statusFilter && statusFilter.trim()) {
      params.status = statusFilter.trim();
    }
    return this.http.get<any[]>(`${this.apiUrl}/all`, { params });
  }

  cancel(id: number): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/${id}/cancel`, {});
  }
}

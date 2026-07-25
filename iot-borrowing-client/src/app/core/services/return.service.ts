import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ReturnService {
  private apiUrl = `${environment.apiUrl}/Return`;

  constructor(private http: HttpClient) { }

  approve(id: number): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/${id}/approve`, {});
  }

  reject(id: number): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/${id}/reject`, {});
  }

  returnEquipment(id: number, data: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/${id}/return`, data);
  }

  createPenalty(data: { userId: number; borrowRequestId?: number; penaltyReason: string; penaltyDays: number }): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/penalty`, data);
  }
}

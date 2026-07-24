import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class EquipmentService {
  private apiUrl = `${environment.apiUrl}/equipment`;
  private categoryApiUrl = `${environment.apiUrl}/categories`;

  constructor(private http: HttpClient) { }

  getAllEquipmentModel(categoryIdOrQuery?: any, equipmentTypeId?: number, search?: string, status?: string): Observable<any> {
    if (typeof categoryIdOrQuery === 'string') {
      return this.http.get<any>(`${this.apiUrl}`);
    }

    let params: any = {};
    if (categoryIdOrQuery && categoryIdOrQuery > 0) params.categoryId = categoryIdOrQuery;
    if (equipmentTypeId && equipmentTypeId > 0) params.equipmentTypeId = equipmentTypeId;
    if (search && search.trim()) params.search = search.trim();
    if (status && status.trim()) params.status = status.trim();

    return this.http.get<any[]>(this.apiUrl, { params });
  }

  getCategories(): Observable<any[]> {
    return this.http.get<any[]>(this.categoryApiUrl);
  }

  getEquipmentTypes(categoryId?: number, search?: string): Observable<any[]> {
    let params: any = {};
    if (categoryId && categoryId > 0) params.categoryId = categoryId;
    if (search && search.trim()) params.search = search.trim();
    return this.http.get<any[]>(`${environment.apiUrl}/EquipmentTypes`, { params });
  }

  createEquipmentType(data: any): Observable<any> {
    return this.http.post<any>(`${environment.apiUrl}/EquipmentTypes`, data);
  }

  updateEquipmentType(id: number, data: any): Observable<any> {
    return this.http.put<any>(`${environment.apiUrl}/EquipmentTypes/${id}`, data);
  }

  deleteEquipmentType(id: number): Observable<any> {
    return this.http.delete<any>(`${environment.apiUrl}/EquipmentTypes/${id}`);
  }

  createCategory(data: any): Observable<any> {
    return this.http.post<any>(this.categoryApiUrl, data);
  }

  updateCategory(id: number, data: any): Observable<any> {
    return this.http.put<any>(`${this.categoryApiUrl}/${id}`, data);
  }

  deleteCategory(id: number): Observable<any> {
    return this.http.delete<any>(`${this.categoryApiUrl}/${id}`);
  }

  bulkCreate(data: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/bulk`, data);
  }

  updateStatus(id: number, status: string): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}/status`, { status });
  }

  updateEquipment(id: number, data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, data);
  }

  deleteEquipment(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}

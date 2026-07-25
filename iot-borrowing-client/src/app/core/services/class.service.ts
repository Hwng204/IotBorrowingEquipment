import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ClassDto {
  id: number;
  classCode: string;
  className: string;
  teacherId: number;
  teacherName: string;
  studentCount: number;
  students: any[];
}

export interface CreateClassDto {
  classCode: string;
  className: string;
  teacherId: number;
}

@Injectable({
  providedIn: 'root'
})
export class ClassService {
  private apiUrl = `${environment.apiUrl}/Classes`;

  constructor(private http: HttpClient) {}

  getAll(search: string = ''): Observable<ClassDto[]> {
    let url = this.apiUrl;
    if (search) {
      url += `?search=${encodeURIComponent(search)}`;
    }
    return this.http.get<ClassDto[]>(url);
  }

  getById(id: number): Observable<ClassDto> {
    return this.http.get<ClassDto>(`${this.apiUrl}/${id}`);
  }

  create(dto: CreateClassDto): Observable<any> {
    return this.http.post(this.apiUrl, dto);
  }

  update(id: number, dto: CreateClassDto): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, dto);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  addStudent(classId: number, studentId: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${classId}/students`, { studentId });
  }

  removeStudent(classId: number, studentId: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${classId}/students/${studentId}`);
  }
}

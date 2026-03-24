import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Teacher } from '../models/teacher';

@Injectable({
  providedIn: 'root'
})
export class TeacherService {
  Url = "https://localhost:7079/api/Teacher";

  constructor(private http: HttpClient) { }

  // Method to fetch teachers
  getTeacher(): Observable<Teacher[]> {
    return this.http.get<Teacher[]>(this.Url);
  }
  addTeacher(teacher: Teacher): Observable<Teacher> {
    return this.http.post<Teacher>(this.Url, teacher);
  }
  deleteTeacher(id: number): Observable<void> {
    return this.http.delete<void>(`${this.Url}/${id}`);
  }
  updateTeacher(id: number, teacher: Teacher): Observable<Teacher> {
    return this.http.put<Teacher>(`${this.Url}/${id}`, teacher);
  }

  
}

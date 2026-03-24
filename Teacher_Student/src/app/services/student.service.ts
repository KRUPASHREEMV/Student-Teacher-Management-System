import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Student } from '../models/student';

@Injectable({
  providedIn: 'root'
})
export class StudentService {
  Url="https://localhost:7079/api/Student";

  constructor(private http:HttpClient) { }
  createStudent(student:Student):Observable<Student>{
    return this.http.post<Student>(this.Url,student);
  }
  getAllStudents():Observable<Student[]>{
    return this.http.get<Student[]>(this.Url);
  }
  updateStudent(id:number,student:Student):Observable<Student>{
    return this.http.put<Student>(`${this.Url}/${id}`,student);
  }
  deleteStudent(id:number):Observable<void>{
    return this.http.delete<any>(`${this.Url}/${id}`);
  }
}

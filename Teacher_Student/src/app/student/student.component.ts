import { CommonModule, NgClass } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { TeacherService } from '../services/teacher.service';
import { StudentService } from '../services/student.service';
import { Student } from '../models/student';
import { Teacher } from '../models/teacher';


@Component({
  selector: 'app-student',
  imports: [FormsModule, ReactiveFormsModule, FormsModule,CommonModule],
  templateUrl: './student.component.html',
  styleUrls: ['./student.component.css']
})
export class StudentComponent {
  students:Student[]=[];
  teachers:Teacher[]=[];
  student:Student={
    id:null,
    name:'',
    teacherId:null,
     teacherName :null
  };
  isEditMode:boolean=false;

  constructor(private teacherService: TeacherService, private studentService: StudentService) { }
  ngOnInit() {
    this.loadStudent();
    this.loadTeacher();
  }
  loadStudent(){
    this.studentService.getAllStudents().subscribe((data:Student[])=>{
      this.students=data;
    },(error)=>{
      console.error('Error fetching students:',error);
    });
  }

  loadTeacher(){
    this.teacherService.getTeacher().subscribe((data:Teacher[])=>{
      this.teachers=data;
    },(error)=>{
      console.error('Error fetching teachers:',error);
    });
  }

editStudent(student:Student){
this.student={...student};
this.isEditMode=true;
}

deleteStudent(studentId: number) {
  this.studentService.deleteStudent(studentId).subscribe(() => {
    this.loadStudent();
  }, (error) => {
    console.error('Error deleting student:', error);
  });
}
onSubmit() {
  if (this.isEditMode) {
    this.studentService.updateStudent(this.student.id !, this.student).subscribe((res: Student) => {
      console.log('Student updated:', res);
      this.loadStudent();
     
      this.isEditMode = false;
      this.resetForm();
    }, (error) => {
      console.error('Error updating student:', error);
    });
  } else {
    this.studentService.createStudent(this.student).subscribe((res: Student) => {
      console.log('Student created:', res);
      this.loadStudent();
     
      this.resetForm();
    }, (error) => {
      console.error('Error creating student:', error);
    });
  }
    
  }
resetForm() {
  this.student = {
    id: null,
    name: '',
    teacherId: null,
      teacherName :null
  };
  this.isEditMode = false;
}


}




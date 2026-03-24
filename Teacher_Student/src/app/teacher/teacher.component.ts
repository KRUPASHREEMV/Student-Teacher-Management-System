import { Component } from '@angular/core';
import { TeacherService } from '../services/teacher.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Teacher } from '../models/teacher';
import { StudentService } from '../services/student.service';

@Component({
  selector: 'app-teacher',
  imports: [FormsModule,CommonModule],
  templateUrl: './teacher.component.html',
  styleUrl: './teacher.component.css'
})
export class TeacherComponent 
{

  update :boolean=false;

  isFormVisible = false;
  teachers: Teacher[] = [];
  teacher: Teacher=
  {
  id:null,
  name: '',
  student: []
  
  }

   onSubmit() {
    if(this.update){
      this.Update(this.teacher.id!,this.teacher);
      this.isFormVisible = false;
      this.update=false;
      this.teacher={
        id:null,
        name: '',
        student: []
      };
      this.loadTeacher();
    }
    else{
          this.AddTeacher();
    }
    
}
ngOnInit(){
  this.loadTeacher();
  
}
loadTeacher()
{
  this.teacherservice.getTeacher().subscribe((teacher: Teacher[]) => {
    this.teachers = teacher;
    console.log(this.teachers);
  });
}
toggleForm() {
  this.isFormVisible = !this.isFormVisible;
}
editTeacher(teacher: Teacher) {
  this.teacher = teacher;
  this.isFormVisible = true;
  this.update=true;
 

}
Update(id:number,teacher:Teacher)
{
  this.teacherservice.updateTeacher(id,teacher).subscribe(() => {
      // After updating a teacher, refresh the list of teachers
      this.loadTeacher();
      console.log(this.teachers);
    });
}

  constructor(private teacherservice: TeacherService,private   studentService:StudentService) { }
  Delete(id:number) 
  {
    this.studentService.deleteStudent(id).subscribe(() => {
      // After deletion, refresh the list of teachers
      this.loadTeacher();
        console.log(this.teachers);
      });
 

  }
  DeleteTeacher(id: number) {
    console.log('Deleting teacher with ID:', id);
  this.teacherservice.deleteTeacher(id).subscribe(() => {
    // After deletion, refresh the list of teachers
    this.loadTeacher();
  });

}


  AddTeacher() {
    this.teacherservice.addTeacher(this.teacher).subscribe(() => {
      // After adding a teacher, refresh the list of teachers
       this.loadTeacher();
        console.log(this.teachers);
        this.teacher = {
          id:null,
          name: '',
          student: []
        };
        this.isFormVisible = false;
      });

    }

    
    

    
   


  }


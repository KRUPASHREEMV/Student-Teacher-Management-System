import { Student } from "./student";

export interface Teacher {
    id ?:number | null,
    name:string,
   student ?:Student[] | null
}

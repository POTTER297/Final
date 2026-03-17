นาย ภูริศ สืบจิต 683450190-5


Class Diagram

```mermaid
classDiagram
    class Program {
        +Main(string[] args)
    }
    class Student {
        +string Name
        +string ID
        +double Score
        +GetGrade() string
    }
    class StudentList {
        -List~Student~ students
        +AddStudent(Student s)
        +DisplayAll()
    }
    class ClassRoom {
        +string ClassName
        +StudentList Students
    }

    Program --> StudentList : ใช้จัดการข้อมูล
    StudentList "1" *-- "many" Student : เก็บข้อมูล
    ClassRoom o-- StudentList : ประกอบด้วย


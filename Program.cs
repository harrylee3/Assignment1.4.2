/* Write a class: “Student” with properties: StudentId (int), StudentFirstName (string), StudentLastName (string),
   StudentGrade (char). Instantiate the class and assign data to properties. Display the data back on console. */

Student student = new Student();
student.StudentId = 1742;
student.StudentFirstName = "Harry";
student.StudentLastName = "Barnes";
student.StudentGrade = 'A';
Console.WriteLine($"Student ID: {student.StudentId}\nStudent First Name: {student.StudentFirstName}");
Console.WriteLine($"Student Last Name: {student.StudentLastName}\nStudent Grade: {student.StudentGrade}");


class Student
{
    public int StudentId { get; set; }
    public string StudentFirstName { get; set; }
    public string StudentLastName { get; set; }
    public char StudentGrade { get; set; }
}

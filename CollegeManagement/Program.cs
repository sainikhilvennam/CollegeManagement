using System;
using System.Collections.Generic;
using CollegeManagement.BLL;
using CollegeManagement.Models;

namespace CollegeManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentBLL studentBLL = new StudentBLL();

            // Create
            Student newStudent = new Student
            {
                Name = "John Doe",
                Email = "john@example.com",
                Age = 20,
                Course = "Computer Science",
                EnrollmentDate = DateTime.Now
            };

            if (studentBLL.AddStudent(newStudent))
                Console.WriteLine("Student added successfully!");

            // Read All
            Console.WriteLine("\nAll Students:");
            List<Student> students = studentBLL.GetAllStudents();
            foreach (Student s in students)
            {
                Console.WriteLine($"ID: {s.StudentId}, Name: {s.Name}, Email: {s.Email}, Course: {s.Course}");
            }

            // Read by ID
            if (students.Count > 0)
            {
                Student student = studentBLL.GetStudentById(students[0].StudentId);
                if (student != null)
                    Console.WriteLine($"\nFound Student: {student.Name}");
            }

            // Update
            if (students.Count > 0)
            {
                students[0].Name = "Jane Doe";
                if (studentBLL.UpdateStudent(students[0]))
                    Console.WriteLine("Student updated successfully!");
            }

            // Delete
            if (students.Count > 0)
            {
                if (studentBLL.DeleteStudent(students[0].StudentId))
                    Console.WriteLine("Student deleted successfully!");
            }

            Console.ReadKey();
        }
    }
}

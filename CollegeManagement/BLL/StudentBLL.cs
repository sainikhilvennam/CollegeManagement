using System;
using System.Collections.Generic;
using CollegeManagement.DAL;
using CollegeManagement.Models;

namespace CollegeManagement.BLL
{
    public class StudentBLL
    {
        private StudentDAL studentDAL = new StudentDAL();

        public bool AddStudent(Student student)
        {
            if (ValidateStudent(student))
            {
                return studentDAL.AddStudent(student) > 0;
            }
            return false;
        }

        public List<Student> GetAllStudents()
        {
            return studentDAL.GetAllStudents();
        }

        public Student GetStudentById(int id)
        {
            if (id > 0)
                return studentDAL.GetStudentById(id);
            return null;
        }

        public bool UpdateStudent(Student student)
        {
            if (ValidateStudent(student) && student.StudentId > 0)
            {
                return studentDAL.UpdateStudent(student) > 0;
            }
            return false;
        }

        public bool DeleteStudent(int id)
        {
            if (id > 0)
                return studentDAL.DeleteStudent(id) > 0;
            return false;
        }

        private bool ValidateStudent(Student student)
        {
            return !string.IsNullOrEmpty(student.Name) && 
                   !string.IsNullOrEmpty(student.Email) && 
                   student.Age > 0 && 
                   !string.IsNullOrEmpty(student.Course);
        }
    }
}
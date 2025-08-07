using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using CollegeManagement.Models;

namespace CollegeManagement.DAL
{
    public class StudentDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["CollegeDB"].ConnectionString;

        public int AddStudent(Student student)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Students (Name, Email, Age, Course, EnrollmentDate) VALUES (@Name, @Email, @Age, @Course, @EnrollmentDate)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Age", student.Age);
                cmd.Parameters.AddWithValue("@Course", student.Course);
                cmd.Parameters.AddWithValue("@EnrollmentDate", student.EnrollmentDate);
                
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        StudentId = (int)reader["StudentId"],
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Age = (int)reader["Age"],
                        Course = reader["Course"].ToString(),
                        EnrollmentDate = (DateTime)reader["EnrollmentDate"]
                    });
                }
            }
            return students;
        }

        public Student GetStudentById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students WHERE StudentId = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                
                if (reader.Read())
                {
                    return new Student
                    {
                        StudentId = (int)reader["StudentId"],
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Age = (int)reader["Age"],
                        Course = reader["Course"].ToString(),
                        EnrollmentDate = (DateTime)reader["EnrollmentDate"]
                    };
                }
            }
            return null;
        }

        public int UpdateStudent(Student student)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Students SET Name=@Name, Email=@Email, Age=@Age, Course=@Course WHERE StudentId=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", student.StudentId);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Age", student.Age);
                cmd.Parameters.AddWithValue("@Course", student.Course);
                
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int DeleteStudent(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Students WHERE StudentId = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
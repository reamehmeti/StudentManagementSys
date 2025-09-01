using StudentManagementSys.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace StudentManagementSys.Services
{
    public class StudentCourseServices
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connString"].ConnectionString);

        public DataSet GetAllStudentCourse()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetAllStudentCourse", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool InsertStudentCourse(StudentCourse sc, string insertBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_InsertStudentCourse", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@studentID", sc.StudentId);
                cmd.Parameters.AddWithValue("@courseID", sc.CourseId);
                cmd.Parameters.AddWithValue("@academic_YearID", sc.Academic_YearId);
                cmd.Parameters.AddWithValue("@insertBy", insertBy);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public DataSet GetStudentCourseById(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetStudentCourseById", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool EditStudentCourse(int id, StudentCourse sc, string lub)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_EditStudentCourse", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@studentID", sc.StudentId);
                cmd.Parameters.AddWithValue("@courseID", sc.CourseId);
                cmd.Parameters.AddWithValue("@academic_YearID", sc.Academic_YearId);
                cmd.Parameters.AddWithValue("@lub", lub);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteStudentCourse(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_DeleteStudentCourse", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public DataSet GetEnrollments(int courseID, int yearID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetEnrollments", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@courseID", courseID);
                cmd.Parameters.AddWithValue("@yearID", yearID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet GetStudents(int classID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetStudents", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@classID", classID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
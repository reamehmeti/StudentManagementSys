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
    public class TeacherCourseServices
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connString"].ConnectionString);

        public DataSet GetAllTeacherCourse()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetAllTeacherCourse", conn);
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

        public bool InsertTeacherCourse(TeacherCourse tc, string insertBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_InsertTeacherCourse", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@teacherID", tc.TeacherId);
                cmd.Parameters.AddWithValue("@courseID", tc.CourseId);
                cmd.Parameters.AddWithValue("@academic_YearID", tc.Academic_YearId);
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

        public DataSet GetTeacherCourseById(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetTeacherCourseById", conn);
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

        public bool EditTeacherCourse(int id, TeacherCourse tc, string lub)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_EditTeacherCourse", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@teacherID", tc.TeacherId);
                cmd.Parameters.AddWithValue("@courseID", tc.CourseId);
                cmd.Parameters.AddWithValue("@academic_YearID", tc.Academic_YearId);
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

        public bool DeleteTeacherCourse(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_DeleteTeacherCourse", conn);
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

        public DataSet GetCoursesByTeacher(string userID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetCoursesByTeacher", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@userID", userID);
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
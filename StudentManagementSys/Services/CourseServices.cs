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
    public class CourseServices
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connString"].ConnectionString);

        public DataSet GetAllCourses()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetAllCourses", conn);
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

        public bool InsertCourse(Course course, string insertBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_InsertCourse", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@code", course.Code);
                cmd.Parameters.AddWithValue("@name", course.Name);
                cmd.Parameters.AddWithValue("@description", course.Description);
                cmd.Parameters.AddWithValue("@type", course.Type);
                cmd.Parameters.AddWithValue("@credits", course.Credits);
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

        public DataSet GetCourseById(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetCourseById", conn);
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

        public bool EditCourse(int id, Course course, string lub)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_EditCourse", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@code", course.Code);
                cmd.Parameters.AddWithValue("@name", course.Name);
                cmd.Parameters.AddWithValue("@description", course.Description);
                cmd.Parameters.AddWithValue("@type", course.Type);
                cmd.Parameters.AddWithValue("@credits", course.Credits);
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

        public bool DeleteCourse(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_DeleteCourse", conn);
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

        public int GetCourseTotal()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetCourseTotal", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter returnParameter = cmd.Parameters.Add("RetVal", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                return Convert.ToInt32(returnParameter.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
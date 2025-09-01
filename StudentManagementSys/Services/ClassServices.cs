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
    public class ClassServices
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connString"].ConnectionString);

        public DataSet GetAllClasses()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetAllClasses", conn);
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

        public bool InsertClass(Class clss, string insertBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_InsertClass", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@courseID", clss.CourseId);
                cmd.Parameters.AddWithValue("@teacherID", clss.TeacherId);
                cmd.Parameters.AddWithValue("@date", clss.Date);
                cmd.Parameters.AddWithValue("@duration", clss.Duration);
                cmd.Parameters.AddWithValue("@topic", clss.Topic);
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

        public DataSet GetClassById(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetClassById", conn);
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

        public bool EditClass(int id, Class clss, string lub)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_EditClass", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@courseID", clss.CourseId);
                cmd.Parameters.AddWithValue("@teacherID", clss.TeacherId);
                cmd.Parameters.AddWithValue("@date", clss.Date);
                cmd.Parameters.AddWithValue("@duration", clss.Duration);
                cmd.Parameters.AddWithValue("@topic", clss.Topic);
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

        public bool DeleteClass(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_DeleteClass", conn);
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

        public DataSet GetClassesByTeacher(string userID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetClassesByTeacher", conn);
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
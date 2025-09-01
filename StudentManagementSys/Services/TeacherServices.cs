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
    public class TeacherServices
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connString"].ConnectionString);

        public DataSet GetAllTeachers()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetAllTeachers", conn);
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

        public bool InsertTeacher(Teacher teacher, string insertBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_InsertTeacher", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@teacherID", teacher.TeacherId);
                cmd.Parameters.AddWithValue("@userID", teacher.UserId);
                cmd.Parameters.AddWithValue("@firstName", teacher.FirstName);
                cmd.Parameters.AddWithValue("@lastName", teacher.LastName);
                cmd.Parameters.AddWithValue("@gender", teacher.Gender);
                cmd.Parameters.AddWithValue("@birthdate", teacher.Birthdate);
                cmd.Parameters.AddWithValue("@joinDate", teacher.JoinDate);
                cmd.Parameters.AddWithValue("@salary", teacher.Salary);
                cmd.Parameters.AddWithValue("@privateEmail", teacher.PrivateEmail);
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

        public DataSet GetTeacherById(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetTeacherById", conn);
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

        public bool EditTeacher(int id, Teacher teacher, string lub)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_EditTeacher", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@teacherID", teacher.TeacherId);
                cmd.Parameters.AddWithValue("@userID", teacher.UserId);
                cmd.Parameters.AddWithValue("@firstName", teacher.FirstName);
                cmd.Parameters.AddWithValue("@lastName", teacher.LastName);
                cmd.Parameters.AddWithValue("@gender", teacher.Gender);
                cmd.Parameters.AddWithValue("@birthdate", teacher.Birthdate);
                cmd.Parameters.AddWithValue("@joinDate", teacher.JoinDate);
                cmd.Parameters.AddWithValue("@salary", teacher.Salary);
                cmd.Parameters.AddWithValue("@privateEmail", teacher.PrivateEmail);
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

        public bool DeleteTeacher(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_DeleteTeacher", conn);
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

        public DataSet GetTeacherByUserId(string userID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetTeacherByUserId", conn);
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

        public int GetTeacherTotal()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetTeacherTotal", conn);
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
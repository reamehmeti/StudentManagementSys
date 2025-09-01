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
    public class StudentServices
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connString"].ConnectionString);

        public DataSet GetAllStudents()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetAllStudents", conn);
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

        public bool InsertStudent(Student student, string insertBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_InsertStudent", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@studentID", student.StudentId);
                cmd.Parameters.AddWithValue("@userID", student.UserId);
                cmd.Parameters.AddWithValue("@firstName", student.FirstName);
                cmd.Parameters.AddWithValue("@lastName", student.LastName);
                cmd.Parameters.AddWithValue("@gender", student.Gender);
                cmd.Parameters.AddWithValue("@birthdate", student.Birthdate);
                cmd.Parameters.AddWithValue("@address", student.Address);
                cmd.Parameters.AddWithValue("@enrollmentDate", student.EnrollmentDate);
                cmd.Parameters.AddWithValue("@tuitionFee", student.TuitionFee);
                cmd.Parameters.AddWithValue("@privateEmail", student.PrivateEmail);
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

        public DataSet GetStudentById(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetStudentById", conn);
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

        public bool EditStudent(int id, Student student, string lub)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_EditStudent", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@studentID", student.StudentId);
                cmd.Parameters.AddWithValue("@userID", student.UserId);
                cmd.Parameters.AddWithValue("@firstName", student.FirstName);
                cmd.Parameters.AddWithValue("@lastName", student.LastName);
                cmd.Parameters.AddWithValue("@gender", student.Gender);
                cmd.Parameters.AddWithValue("@birthdate", student.Birthdate);
                cmd.Parameters.AddWithValue("@address", student.Address);
                cmd.Parameters.AddWithValue("@enrollmentDate", student.EnrollmentDate);
                cmd.Parameters.AddWithValue("@tuitionFee", student.TuitionFee);
                cmd.Parameters.AddWithValue("@privateEmail", student.PrivateEmail);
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

        public bool DeleteStudent(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_DeleteStudent", conn);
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

        public DataSet GetStudentByUserId(string userID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetStudentByUserId", conn);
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

        public int GetStudentTotal()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetStudentTotal", conn);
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
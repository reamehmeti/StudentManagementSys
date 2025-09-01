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
    public class GradeServices
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connString"].ConnectionString);

        public DataSet GetAllGrades()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetAllGrades", conn);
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

        public bool InsertGrade(Grade grade, string insertBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_InsertGrade", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@student_CourseID", grade.Student_CourseId);
                cmd.Parameters.AddWithValue("@value", grade.Value);
                cmd.Parameters.AddWithValue("@comment", grade.Comment);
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

        public bool DeleteGrade(int courseID, int yearID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_DeleteGrade", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@courseID", courseID);
                cmd.Parameters.AddWithValue("@yearID", yearID);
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

        public DataSet GetGradesByStudent(string userID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetGradesByStudent", conn);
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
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
    public class AcademicYearServices
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connString"].ConnectionString);

        public DataSet GetAllAcademicYears()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetAllAcademicYears", conn);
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

        public bool InsertAcademicYear(AcademicYear year, string insertBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_InsertAcademicYear", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@startDate", year.StartDate);
                cmd.Parameters.AddWithValue("@endDate", year.EndDate);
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

        public DataSet GetAcademicYearById(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetAcademicYearById", conn);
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

        public bool EditAcademicYear(int id, AcademicYear year, string lub)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_EditAcademicYear", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@startDate", year.StartDate);
                cmd.Parameters.AddWithValue("@endDate", year.EndDate);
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

        public bool DeleteAcademicYear(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_DeleteAcademicYear", conn);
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
    }
}
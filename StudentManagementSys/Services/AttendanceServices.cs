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
    public class AttendanceServices
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connString"].ConnectionString);

        public DataSet GetAllAttendance()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetAllAttendance", conn);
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

        public bool InsertAttendance(Attendance attendance, string insertBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_InsertAttendance", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@classID", attendance.ClassId);
                cmd.Parameters.AddWithValue("@studentID", attendance.StudentId);
                cmd.Parameters.AddWithValue("@isPresent", attendance.IsPresent);
                cmd.Parameters.AddWithValue("@comment", attendance.Comment);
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

        public bool DeleteAttendance(int classID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_DeleteAttendance", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@classID", classID);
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
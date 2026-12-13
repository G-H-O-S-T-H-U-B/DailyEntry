using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Dokaan.commanClass
{
    public class commanCode
    {
        static string conStr = System.Configuration.ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        // GET DATASET
        public static DataSet getDataSet(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        return ds;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }

        // GET DATATABLE
        public static DataTable getDataTable(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }


        // FILLS GRIDVIEW 
        public static void gvFill(GridView gvName, string query)
        {
            try
            {
                DataTable dt = getDataTable(query);
                if (dt.Rows.Count > 0)
                {
                    gvName.DataSource = dt;
                    gvName.DataBind();
                }
                else
                {
                    gvName.DataSource = null;
                    gvName.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        // FILLS DROPDOWNLIST
        public static void drpfill(DropDownList drpName, string query, string valueField, string textField)
        {
            try
            {
                DataTable dt = getDataTable(query);

                if (dt.Rows.Count > 0)
                {
                    drpName.DataSource = dt;
                    drpName.DataValueField = valueField;
                    drpName.DataTextField = textField;
                    drpName.DataBind();
                }
                else
                {
                    drpName.DataSource = null;
                    drpName.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }

        // FILLS DROPDOWNLIST AND SELECTS VALUE BASED ON ID
        public static void drpfill(DropDownList drpName, string query, string valueField, string textField, string id)
        {
            try
            {
                DataTable dt = getDataTable(query);

                if (dt.Rows.Count > 0)
                {
                    drpName.DataSource = dt;
                    drpName.DataValueField = valueField;
                    drpName.DataTextField = textField;
                    drpName.DataBind();

                    drpName.SelectedValue = id;
                }
                else
                {
                    drpName.DataSource = null;
                    drpName.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }

        // USE SP_CRUD DATA ENTRY
        public static void sp_CrudDataEntry(string crudOperation, DataTable dt)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_CrudEntry", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // CRUD OPERATION
                        if (!string.IsNullOrEmpty(crudOperation))
                        {
                            cmd.Parameters.AddWithValue("@crud", crudOperation);
                        }

                        // Check if we actually have a row to process
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            DataRow row = dt.Rows[0];

                            // Helper function to check if column exists and has data before adding
                            void AddParamIfExists(string columnName, string paramName)
                            {
                                if (dt.Columns.Contains(columnName) &&
                                    row[columnName] != DBNull.Value &&
                                    !string.IsNullOrEmpty(row[columnName].ToString()))
                                {
                                    cmd.Parameters.AddWithValue(paramName, row[columnName].ToString());
                                }
                            }

                            //BILL
                            AddParamIfExists("bill_id", "@bill_id");
                            AddParamIfExists("bill_name", "@bill_name");

                            // CUSTOMER
                            AddParamIfExists("customer_id", "@customer_id");
                            AddParamIfExists("name", "@name");
                            AddParamIfExists("mobile", "@mobile");

                            // CUSTOMER WORK 
                            AddParamIfExists("work_id", "@work_id");
                            AddParamIfExists("work_master_id", "@work_master_id");
                            AddParamIfExists("status_master_id", "@status_master_id");
                            AddParamIfExists("application_id", "@application_id");
                            AddParamIfExists("total_amount", "@total_amount");
                            AddParamIfExists("received_amount", "@received_amount");
                            AddParamIfExists("work_taken_date", "@work_taken_date");
                            AddParamIfExists("fee", "@fee");
                            AddParamIfExists("description", "@description");
                            AddParamIfExists("agent_name", "@agent_name");

                            // TRANSACTIONS
                            AddParamIfExists("transaction_master_id", "@transaction_master_id");
                            AddParamIfExists("mode", "@mode"); 
                            AddParamIfExists("transaction_amount", "@transaction_amount");
                            AddParamIfExists("transaction_date", "@transaction_date");
                        }

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }

        // EXPENSE ENTRY

        public static void sp_CrudExpense(string crudOperation, DataTable dt)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_CrudExpense", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // CRUD OPERATION
                        if (!string.IsNullOrEmpty(crudOperation))
                        {
                            cmd.Parameters.AddWithValue("@crud", crudOperation);
                        }

                        // Check if we actually have a row to process
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            DataRow row = dt.Rows[0];

                            // Helper function to check if column exists and has data before adding
                            void AddParamIfExists(string columnName, string paramName)
                            {
                                if (dt.Columns.Contains(columnName) &&
                                    row[columnName] != DBNull.Value &&
                                    !string.IsNullOrEmpty(row[columnName].ToString()))
                                {
                                    cmd.Parameters.AddWithValue(paramName, row[columnName].ToString());
                                }
                            }

                            // CUSTOMER WORK 
                            AddParamIfExists("expense_id", "@expense_id");
                            AddParamIfExists("reason", "@reason");
                            AddParamIfExists("expense_date", "@expense_date");
                            AddParamIfExists("expense_description", "@expense_description");
                            AddParamIfExists("expense_amount", "@expense_amount");
                            AddParamIfExists("expense_mode", "@expense_mode");
                        }

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }

        // CRUD AGENT AND AGENT WORK
        public static void sp_CrudAgent(string crudOperation, int agentId, string agentName, string agentMobile, DataTable dt)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_CrudAgent", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // CRUD OPERATION
                        if (!string.IsNullOrEmpty(crudOperation))
                        {
                            cmd.Parameters.AddWithValue("@crud", crudOperation);
                            cmd.Parameters.AddWithValue("@agent_id", agentId);
                            cmd.Parameters.AddWithValue("@agent_name", agentName);
                            cmd.Parameters.AddWithValue("@agent_mobile", agentMobile);
                            cmd.Parameters.AddWithValue("@agent_work_type", dt);
                        }

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }

        // GET MAX VALUE FROM TABLE
        public static int getMaxValuePlus1(string columnName,string tblName)
        {
            try
            {
                string query = $@"select max({columnName}) as maxColId from {tblName}";
                DataTable dt = getDataTable(query);

                if (dt.Rows.Count > 0 && dt.Rows[0]["maxColId"] != DBNull.Value)
                {
                    return Convert.ToInt32(dt.Rows[0]["maxColId"]) + 1;
                }

                return 1;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }

        // FOLDERS CRUD

        //public static void createAllWorkFolder()
        //{
        //    try
        //    {
        //        DataTable dt = getDataTable("select work from work_master");

        //        foreach (DataRow row in dt.Rows)
        //        {
        //            string folderWorkName = row["work"].ToString();
        //            if (string.IsNullOrEmpty(folderWorkName)) throw new Exception("Please enter a valid folder name.");

        //            string workPath = $"~/Works/" + folderWorkName;
        //            createFolder(workPath);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + ex.Message);
        //    }
        //}

        public static void createFolder(string rawPath)
        {
            try
            {
                if (!Directory.Exists(rawPath))
                {
                    Directory.CreateDirectory(rawPath);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void renameFolder(string oldRawPath, string newRawPath)
        {
            try
            {
                if (Directory.Exists(oldRawPath))
                {
                    // Directory.Move is used for renaming/moving directories in .NET
                    Directory.Move(oldRawPath, newRawPath);
                }
                else
                {
                    throw new DirectoryNotFoundException($"The source directory does not exist: {oldRawPath}");
                }
            }
            catch
            {
                throw; // Preserves the original stack trace
            }
        }

        public static void deleteFolderIfEmpty(string rawPath)
        {
            try
            {
                if (Directory.Exists(rawPath))
                {
                    // Check if the directory contains any files or subdirectories
                    if (!Directory.EnumerateFileSystemEntries(rawPath).Any())
                    {
                        Directory.Delete(rawPath);
                    }
                }
            }
            catch
            {
                throw; // Best practice: use 'throw;' instead of 'throw ex;' to preserve the original stack trace
            }
        }

        //public static void updateFolder(DataTable oldDataTable, DataTable newDataTable)
        //{
        //    try
        //    {
        //        string works = "";

        //        foreach (DataRow row in newDataTable.Rows)
        //            works += $"'{row["work_master_id"]}',";

        //        string query = $@"
        //        SELECT agent_name FROM agent WHERE agent_id = {newDataTable.Rows[0]["agent_id"].ToString()};
        //        SELECT work FROM work_master WHERE work_master_id IN ({works.TrimEnd(',')});";

        //        DataSet ds = getDataSet(query);

        //        DataTable agentTable = ds.Tables[0];
        //        DataTable workTable = ds.Tables[1];

        //        // CREATE AGENT FOLDER 
        //        string agentName = agentTable.Rows[0]["agent_name"].ToString();
        //        if (string.IsNullOrEmpty(agentName)) throw new Exception("Please enter a valid folder name.");

        //        string rootPath = "~/Works/" + agentName;
        //        createFolder(rootPath);

        //        // CREATE AGENT WORKS FOLDERS
        //        foreach (DataRow row in workTable.Rows)
        //        {
        //            string folderWorkName = row["work"].ToString();
        //            if (string.IsNullOrEmpty(folderWorkName)) throw new Exception("Please enter a valid folder name.");

        //            string workPath = $"~/Works/{agentName}/" + folderWorkName;
        //            createFolder(workPath);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + ex.Message);
        //    }
        //}

        // NOTIFICATION COUNT
        public static void initNotification(Label lbl1, Label lbl2, Label lbl3, Label lbl5)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = @"SELECT
	                                SUM(CASE WHEN status_master_id = 1 THEN 1 ELSE 0 END) as pending,
	                                SUM(CASE WHEN status_master_id = 2 THEN 1 ELSE 0 END) as proccess,
	                                SUM(CASE WHEN status_master_id = 3 THEN 1 ELSE 0 END) as query,
	                                SUM(CASE WHEN status_master_id = 4 THEN 1 ELSE 0 END) as reject,
	                                SUM(CASE WHEN status_master_id = 5 THEN 1 ELSE 0 END) as done
                                    FROM work;";
                    DataTable dt = getDataTable(query);
                    if (dt.Rows.Count > 0)
                    {
                        if ((dt.Rows[0]["pending"].ToString() != DBNull.Value.ToString()) && (dt.Rows[0]["pending"].ToString() != "0")) { lbl1.Text = dt.Rows[0]["pending"].ToString(); } else { lbl1.Visible = false; }
                        if ((dt.Rows[0]["proccess"].ToString() != DBNull.Value.ToString()) && (dt.Rows[0]["proccess"].ToString() != "0")) { lbl2.Text = dt.Rows[0]["proccess"].ToString(); } else { lbl2.Visible = false; }
                        if ((dt.Rows[0]["query"].ToString() != DBNull.Value.ToString()) && (dt.Rows[0]["query"].ToString() != "0")) { lbl3.Text = dt.Rows[0]["query"].ToString(); } else { lbl3.Visible = false; }
                        if ((dt.Rows[0]["reject"].ToString() != DBNull.Value.ToString()) && (dt.Rows[0]["reject"].ToString() != "0")) { lbl5.Text = dt.Rows[0]["reject"].ToString(); } else { lbl5.Visible = false; }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }

        public static void updateNotification(Page page)
        {
            try
            {
                if (page == null || page.Master == null) return;

                Label lblPending = (Label)page.Master.FindControl("lblPendingCount");
                Label lblProcess = (Label)page.Master.FindControl("lblProccessCount");
                Label lblQuery = (Label)page.Master.FindControl("lblQueryCount");
                Label lblReject = (Label)page.Master.FindControl("lblRejectCount");
                initNotification(lblPending, lblProcess, lblQuery, lblReject);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }

    }
}
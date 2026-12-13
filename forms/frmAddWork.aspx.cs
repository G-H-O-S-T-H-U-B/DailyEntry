using Dokaan.commanClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Dokaan.forms
{
    public partial class frmAddWork : System.Web.UI.Page
    {
        static string conStr = System.Configuration.ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    string id = Request.QueryString["id"];
                    string back = Request.QueryString["back"];

                    ViewState["id"] = id;
                    ViewState["back"] = back;

                    if (!string.IsNullOrEmpty(id))
                    {
                        readAll(id);
                    }
                    txtWorkName.Focus();

                    initDropdown(); 
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void initDropdown()
        {
            commanCode.drpfill(drpStatus, "select * from status_master", "status_master_id", "status");
        }

        protected void readAll(string id)
        {
            try
            {
                string query = @"select * from work_master
                                where work_master_id = ";
                DataTable dt = commanCode.getDataTable(query + id);
                if (dt.Rows.Count > 0)
                {
                    txtWorkName.Text = dt.Rows[0]["work"].ToString();
                    ViewState["workName"] = dt.Rows[0]["work"].ToString();
                    txtFee.Text = dt.Rows[0]["fee"].ToString();
                    txtServiceCharge.Text = dt.Rows[0]["service_charge"].ToString();
                    txtLink.Text = dt.Rows[0]["tracking_link"].ToString();
                    drpStatus.SelectedValue = dt.Rows[0]["default_status"].ToString();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["id"] != null)
                {
                    update((string)ViewState["id"]);
                }
                else
                {
                    insert();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void insert()
        {
            try
            {
                string workName = txtWorkName.Text.Trim();
                decimal fee = (!string.IsNullOrEmpty(txtFee.Text.Trim())) ? Convert.ToDecimal(txtFee.Text.Trim()) : 0;
                decimal serviceCharge = (!string.IsNullOrEmpty(txtServiceCharge.Text.Trim())) ? Convert.ToDecimal(txtServiceCharge.Text.Trim()) : 0;
                string link = txtLink.Text.Trim();
                string default_status = drpStatus.SelectedValue.Trim();

                if (!string.IsNullOrEmpty(workName))
                {
                    using (SqlConnection con = new SqlConnection(conStr))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_crud_work_master", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            // Passing parameters
                            cmd.Parameters.AddWithValue("@crud", "INSERT");
                            cmd.Parameters.AddWithValue("@work", workName);
                            cmd.Parameters.AddWithValue("@fee", fee);
                            cmd.Parameters.AddWithValue("@service_charge", serviceCharge);
                            cmd.Parameters.AddWithValue("@tracking_link", link);
                            cmd.Parameters.AddWithValue("@default_status", default_status);

                            con.Open();
                            int status = cmd.ExecuteNonQuery();

                            // CREATE FOLDER FOR THIS WORK 
                            //string rootPath = HostingEnvironment.MapPath("~/Works/" + workName);
                            //commanCode.createFolder(rootPath);

                            Response.Redirect("addWork.aspx");
                        }
                    }
                }
                else
                {
                    txtWorkName.Focus();
                    lblMessage.Text = "First Enter Work Name";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void update(string id)
        {
            try
            {
                string workName = txtWorkName.Text.Trim();
                decimal fee = (!string.IsNullOrEmpty(txtFee.Text.Trim())) ? Convert.ToDecimal(txtFee.Text.Trim()) : 0;
                decimal serviceCharge = (!string.IsNullOrEmpty(txtServiceCharge.Text.Trim())) ? Convert.ToDecimal(txtServiceCharge.Text.Trim()) : 0;
                string link = txtLink.Text.Trim();
                string default_status = drpStatus.SelectedValue.Trim();

                if (!string.IsNullOrWhiteSpace(workName))
                {
                    using (SqlConnection con = new SqlConnection(conStr))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_crud_work_master", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            // Passing parameters
                            cmd.Parameters.AddWithValue("@crud", "UPDATE");
                            cmd.Parameters.AddWithValue("@work_master_id", id);
                            cmd.Parameters.AddWithValue("@work", workName);
                            cmd.Parameters.AddWithValue("@fee", fee);
                            cmd.Parameters.AddWithValue("@service_charge", serviceCharge);
                            cmd.Parameters.AddWithValue("@tracking_link", link);
                            cmd.Parameters.AddWithValue("@default_status", default_status);

                            con.Open();
                            int status = cmd.ExecuteNonQuery();

                            //if(ViewState["workName"] != null)
                            //{
                            //    string oldPath = HostingEnvironment.MapPath("~/Works/" + ViewState["workName"].ToString());
                            //    string newPath = HostingEnvironment.MapPath("~/Works/" + workName);

                            //    if (Directory.Exists(oldPath))
                            //    {
                            //        commanCode.renameFolder(oldPath, newPath);
                            //    }
                            //    else
                            //    {
                            //        commanCode.createFolder(newPath);
                            //    }
                            //}

                            Response.Redirect("addWork.aspx");
                        }
                    }
                }
                else
                {
                    txtWorkName.Focus();
                    lblMessage.Text = "First Enter Work Name";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected object chkParam(string param)
        {
            if (!string.IsNullOrWhiteSpace(param))
            {
                return param;
            }
            return DBNull.Value;
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("addWork.aspx");
        }
    }
}
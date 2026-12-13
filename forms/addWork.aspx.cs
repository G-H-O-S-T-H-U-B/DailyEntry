using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dokaan.commanClass;

namespace Dokaan.forms
{
    public partial class addWork : System.Web.UI.Page
    {
        static string conStr = System.Configuration.ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    btnAddNew.Focus();
                    string query = @"select * from work_master order by work asc";
                    commanCode.gvFill(gvWork, query);
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmAddWork.aspx");
        }

        protected void btnSearch_Click(object sender, ImageClickEventArgs e)
        {
            lblMessage.Text = "";
            string keyWord = txtSearch.Text.Trim();
            string query = string.Empty;

            if (!string.IsNullOrEmpty(keyWord))
            {
                query = $@"select * from work_master
                        where 
                            work like '%{keyWord}%'
                        order by work asc";

                ViewState["SearchQuery"] = query;   // 🔥 SAVE QUERY

                DataTable dt = commanCode.getDataTable(query);
                if (dt.Rows.Count > 0)
                {
                    commanCode.gvFill(gvWork, query);
                }
                else
                {
                    lblMessage.Text = "No records found for the search keyword.";
                    ViewState["SearchQuery"] = null;
                    gvWork.DataSource = null;
                    gvWork.DataBind();
                }
            }
            else
            {
                ViewState["SearchQuery"] = null;
                query = @"select * from work_master order by work asc";
                commanCode.gvFill(gvWork, query);
            }
        }

        protected void gvWork_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvWork.EditIndex = e.NewEditIndex;
            string query = string.Empty;
            if (ViewState["SearchQuery"] != null)
            {
                query = (string)ViewState["SearchQuery"];
            }
            else
            {
                query = @"select * from work_master order by work asc";
            }
            commanCode.gvFill(gvWork, query);

            GridViewRow row = gvWork.Rows[e.NewEditIndex];
            TextBox txtWorkName = (TextBox)row.FindControl("txtWorkName");

            ScriptManager.RegisterStartupScript(this, GetType(), "focus", "setTimeout(function(){ document.getElementById('" + txtWorkName.ClientID + "').focus({preventScroll:true}); }, 100);", true);
        }
        protected void gvWork_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            lblMessage.Text = "";
            gvWork.EditIndex = -1;
            string query = string.Empty;
            if (ViewState["SearchQuery"] != null)
            {
                query = (string)ViewState["SearchQuery"];
            }
            else
            {
                query = @"select * from work_master order by work asc";
            }
            commanCode.gvFill(gvWork, query);
        }

        protected void gvWork_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                // Get the row being updated
                GridViewRow row = gvWork.Rows[e.RowIndex];

                // Find controls inside EditTemplate
                TextBox txtWorkName = (TextBox)row.FindControl("txtWorkName");
                TextBox txtTrackLink = (TextBox)row.FindControl("txtTrackLink");

                string workName = txtWorkName.Text.Trim();
                string link = txtTrackLink.Text.Trim();

                // Get Primary Key (VERY IMPORTANT)
                long wm_id = Convert.ToInt64(gvWork.DataKeys[e.RowIndex].Value);

                if (!string.IsNullOrEmpty(workName))
                {
                    using (SqlConnection con = new SqlConnection(conStr))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_crud_work_master", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@crud", "UPDATE");
                            cmd.Parameters.AddWithValue("@work_master_id", wm_id);
                            cmd.Parameters.AddWithValue("@work", workName);
                            cmd.Parameters.AddWithValue("@tracking_link", link);

                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Exit edit mode
                    gvWork.EditIndex = -1;

                    // Rebind grid
                    string query = string.Empty;
                    if (ViewState["SearchQuery"] != null)
                    {
                        query = (string)ViewState["SearchQuery"];
                    }
                    else
                    {
                        query = @"select * from work_master order by work asc";
                    }
                    commanCode.gvFill(gvWork, query);

                    //lblMessage.Text = "Updated Successfully ✅";
                }
                else
                {
                    lblMessage.Text = "First Enter Work Name";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void gvWork_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                // Get Primary Key (VERY IMPORTANT)
                long wm_id = Convert.ToInt64(gvWork.DataKeys[e.RowIndex].Value);
                string work = gvWork.DataKeys[e.RowIndex][1].ToString();

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_crud_work_master", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@crud", "DELETE");
                        cmd.Parameters.AddWithValue("@work_master_id", wm_id);

                        con.Open();
                        int success = cmd.ExecuteNonQuery();

                        if (success > 0)
                        {
                            string filePath = HostingEnvironment.MapPath("~/Works/" + work);
                            commanCode.deleteFolderIfEmpty(filePath);
                            lblMessage.Text = "Successfully Deleted";
                        }
                        else
                        {
                            lblMessage.Text = "This work is under use can't delete";
                        }
                    }
                }

                // Exit edit mode
                gvWork.EditIndex = -1;

                // Rebind grid
                string query = string.Empty;
                if (ViewState["SearchQuery"] != null)
                {
                    query = (string)ViewState["SearchQuery"];
                }
                else
                {
                    query = @"select * from work_master order by work asc";
                }
                commanCode.gvFill(gvWork, query);
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

    }
}
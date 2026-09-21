using Dokaan.commanClass;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Dokaan.forms
{
    public partial class workEntry : System.Web.UI.Page
    {
        public string mainQuery()
        {
            if (string.IsNullOrEmpty(txtFromDate.Text) || string.IsNullOrEmpty(txtToDate.Text))
            {
                txtFromDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }

            string mainQuery = $@"select * from vw_Entry 
                                where work_taken_date >= '{Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd")} 00:00' 
                                    and work_taken_date <= '{Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd")} 23:59'
                                order by work_taken_date desc";

            return mainQuery;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    btnAddNew.Focus();

                    if (Session["fromDate"] != null && Session["toDate"] != null)
                    {
                        txtFromDate.Text = (string)Session["fromDate"];
                        txtToDate.Text = (string)Session["toDate"];
                    }
                    else
                    {
                        txtFromDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                        txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                    }

                    gvFill(mainQuery());
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmWorkEntry.aspx");
        }

        protected void btnAddExpense_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmExpense.aspx");
        }

        protected void btnSearch_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                lblMessage.Text = "";
                gvWorkRecord.EditIndex = -1;
                string keyWord = txtSearch.Text.Trim();
                string fromDate = txtFromDate.Text.Trim();
                string toDate = txtToDate.Text.Trim();
                Session["fromDate"] = fromDate;
                Session["toDate"] = toDate;
                string query = "";

                if (!string.IsNullOrEmpty(keyWord) && ( !string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate) ))
                {
                    if (Convert.ToDateTime(txtFromDate.Text.Trim() + " 00:00") > Convert.ToDateTime(txtToDate.Text.Trim() + " 23:59"))
                    {
                        txtToDate.Text = "";
                        txtToDate.Focus();
                        return;
                    }

                    query = $@"
                            select * from vw_Entry
                            where 
                                (name like '%{keyWord}%' or
                                mobile like '%{keyWord}%' or
                                work like '%{keyWord}%' or
                                status like '%{keyWord}%') and
                                (work_taken_date >= '{fromDate} 00:00' and work_taken_date <= '{toDate} 23:59')
                            order by work_taken_date desc";
                }
                else if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                {
                    if (Convert.ToDateTime(txtFromDate.Text.Trim() + " 00:00") > Convert.ToDateTime(txtToDate.Text.Trim() + " 23:59"))
                    {
                        txtToDate.Text = "";
                        txtToDate.Focus();
                        return;
                    }

                    query = $@"
                            select * from vw_Entry
                            where 
                                work_taken_date >= '{fromDate} 00:00' and work_taken_date <= '{toDate} 23:59'
                            order by work_taken_date desc";
                }
                else if (!string.IsNullOrEmpty(keyWord))
                {
                    query = $@"
                            select * from vw_Entry
                            where 
                                name like '%{keyWord}%' or
                                mobile like '%{keyWord}%' or
                                work like '%{keyWord}%' or
                                status like '%{keyWord}%'
                            order by work_taken_date desc";
                }
                else
                {
                    ViewState["SearchQuery"] = null;
                    gvFill(mainQuery());
                    return;
                }

                ViewState["SearchQuery"] = query;   // 🔥 SAVE QUERY

                DataTable dt = commanCode.getDataTable(query);
                if (dt.Rows.Count > 0)
                {
                    commanCode.gvFill(gvWorkRecord, query);
                }
                else
                {
                    ViewState["SearchQuery"] = null;
                    lblMessage.Text = "No records found for the search keyword.";
                    gvWorkRecord.DataSource = null;
                    gvWorkRecord.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void btnDailyReport_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                string fromDate = Convert.ToDateTime(txtFromDate.Text.Trim()).ToString("yyyy-MM-dd");
                string toDate = Convert.ToDateTime(txtToDate.Text.Trim()).ToString("yyyy-MM-dd");

                if(string.IsNullOrEmpty(fromDate) || string.IsNullOrEmpty(toDate))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Error Message for Date Validation", "alert('Please select both From Date and To Date.');", true);
                    return;
                }

                Response.Redirect($"frmWorkBill.aspx?fromDate={fromDate}&toDate={toDate}");
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }
        protected void btnBillId_Click(object sender, EventArgs e)
        {
            try
            {
                Button btnBillId = (Button)sender;
                GridViewRow row = (GridViewRow)btnBillId.NamingContainer;
                int rowIndex = row.RowIndex;
                string bill_id = gvWorkRecord.DataKeys[rowIndex].Value.ToString();
                
                Response.Redirect($"frmWorkBill.aspx?bill_id={bill_id}");
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void gvWorkRecord_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowState.HasFlag(DataControlRowState.Edit))
            {
                DropDownList drpWork = (DropDownList)e.Row.FindControl("drpWork");
                DropDownList drpStatus = (DropDownList)e.Row.FindControl("drpStatus");
                TextBox txtCreatedDate = (TextBox)e.Row.FindControl("txtCreatedDate");

                if (drpWork != null && drpStatus != null)
                {
                    commanCode.drpfill(drpWork, $"select work_master_id, work from work_master", "work_master_id", "work");
                    commanCode.drpfill(drpStatus, $"select * from status_master", "status_master_id", "status");
                }

                string drpWorkValue = DataBinder.Eval(e.Row.DataItem, "work_master_id").ToString();
                string drpStatusValue = DataBinder.Eval(e.Row.DataItem, "status_master_id").ToString();
                object createdAtObj = DataBinder.Eval(e.Row.DataItem, "work_taken_date");

                if (createdAtObj != null && createdAtObj != DBNull.Value)
                {
                    DateTime createdAt = Convert.ToDateTime(createdAtObj);
                    txtCreatedDate.Text = createdAt.ToString("yyyy-MM-ddTHH:mm");
                }

                if (drpWork.Items.FindByValue(drpWorkValue) != null && drpStatus.Items.FindByValue(drpStatusValue) != null)
                {
                    drpWork.SelectedValue = drpWorkValue;
                    drpStatus.SelectedValue = drpStatusValue;
                }
            }
        }

        protected void gvWorkRecord_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {

                gvWorkRecord.EditIndex = e.NewEditIndex;
                string query = (string)ViewState["SearchQuery"];
                if (!string.IsNullOrEmpty(query))
                {
                    gvFill(query);
                }
                else
                {
                    gvFill(mainQuery());
                }

                GridViewRow row = gvWorkRecord.Rows[e.NewEditIndex];
                TextBox txtName = (TextBox)row.FindControl("txtName");
                ScriptManager.RegisterStartupScript(this, GetType(), "focus", "setTimeout(function(){ document.getElementById('" + txtName.ClientID + "').focus({preventScroll:true}); }, 100);", true);

            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void gvWorkRecord_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {

                gvWorkRecord.EditIndex = -1;

                string query = (string)ViewState["SearchQuery"];
                if (!string.IsNullOrEmpty(query))
                {
                    gvFill(query);
                }
                else
                {
                    gvFill(mainQuery());
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void gvWorkRecord_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvWorkRecord.Rows[e.RowIndex];

                DataTable dt = new DataTable();

                // BILL
                //dt.Columns.Add("bill_id");
                //dt.Columns.Add("bill_name");

                // CUSTOMER
                dt.Columns.Add("customer_id");
                dt.Columns.Add("name");
                dt.Columns.Add("mobile");

                // CUSTOMER WORK
                dt.Columns.Add("work_id");
                dt.Columns.Add("work_master_id");
                dt.Columns.Add("status_master_id");
                dt.Columns.Add("total_amount");
                dt.Columns.Add("work_taken_date");

                DataRow dr = dt.NewRow();

                //dr["bill_id"] = gvWorkRecord.DataKeys[e.RowIndex][0].ToString();
                //dr["bill_name"] = ;

                dr["customer_id"] = gvWorkRecord.DataKeys[e.RowIndex][1].ToString();
                dr["name"] = ((TextBox)row.FindControl("txtName")).Text.Trim();
                dr["mobile"] = ((TextBox)row.FindControl("txtMobile")).Text.Trim();

                dr["work_id"] = gvWorkRecord.DataKeys[e.RowIndex][2].ToString();
                dr["work_master_id"] = ((DropDownList)row.FindControl("drpWork")).SelectedValue;
                dr["status_master_id"] = ((DropDownList)row.FindControl("drpStatus")).SelectedValue;
                dr["total_amount"] = ((TextBox)row.FindControl("txtAmount")).Text.Trim();
                DateTime getDate = Convert.ToDateTime(((TextBox)row.FindControl("txtCreatedDate")).Text);
                dr["work_taken_date"] = getDate.ToString("yyyy-MM-dd HH:mm:ss");

                dt.Rows.Add(dr);

                commanCode.sp_CrudDataEntry("UPDATE", dt);

                gvWorkRecord.EditIndex = -1;

                string query = (string)ViewState["SearchQuery"];
                if (!string.IsNullOrEmpty(query))
                {
                    gvFill(query);
                }
                else
                {
                    gvFill(mainQuery());
                }
                commanCode.updateNotification(this.Page);
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void gvWorkRecord_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("bill_id");
                dt.Columns.Add("customer_id");
                dt.Columns.Add("work_id");

                DataRow dr = dt.NewRow();
                dr["bill_id"] = gvWorkRecord.DataKeys[e.RowIndex][0].ToString();
                dr["customer_id"] = gvWorkRecord.DataKeys[e.RowIndex][1].ToString();
                dr["work_id"] = gvWorkRecord.DataKeys[e.RowIndex][2].ToString();

                dt.Rows.Add(dr);

                commanCode.sp_CrudDataEntry("DELETE", dt);

                string query = (string)ViewState["SearchQuery"];
                if (!string.IsNullOrEmpty(query))
                {
                    gvFill(query);
                }
                else
                {
                    gvFill(mainQuery());
                }
                commanCode.updateNotification(this.Page);
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        // USER DEFINE FUNCTION

        protected void gvFill(string query)
        {
            commanCode.gvFill(gvWorkRecord, query);

            if (gvWorkRecord.DataSource == null)
            {
                lblMessage.Text = "No records for Today";
            }
        }

        //protected void txtDate_TextChanged(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrEmpty(txtFromDate.Text.Trim()) || string.IsNullOrEmpty(txtToDate.Text.Trim()))
        //    {
        //        return;
        //    }

        //    if (Convert.ToDateTime(txtFromDate.Text.Trim() + " 00:00")  > Convert.ToDateTime(txtToDate.Text.Trim() + " 23:59"))
        //    {
        //        txtToDate.Text = "";
        //        txtToDate.Focus();
        //        return;
        //    }

        //    string query = $@"
        //                    select * from vw_Entry
        //                    where work_taken_date >= '{txtFromDate.Text} 00:00' and work_taken_date <= '{txtToDate.Text} 23:59'
        //                    order by work_taken_date desc";
        //    gvFill(query);
        //}
    }
}
using Dokaan.commanClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Dokaan.forms
{
    public partial class pendingWork : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    gvFill();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("frmWorkEntry.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void gvWorkRecord_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow &&
                e.Row.RowIndex == gvWorkRecord.EditIndex)
            {
                DropDownList drpWork = (DropDownList)e.Row.FindControl("drpWork");
                DropDownList drpStatus = (DropDownList)e.Row.FindControl("drpStatus");
                TextBox txtCreatedDate = (TextBox)e.Row.FindControl("txtCreatedDate");

                if (drpWork != null && drpStatus != null)
                {
                    commanCode.drpfill(drpWork,
                        "select work_master_id, work from work_master",
                        "work_master_id",
                        "work");

                    commanCode.drpfill(drpStatus,
                        "select status_master_id, status from status_master",
                        "status_master_id",
                        "status");
                }

                string drpWorkValue = DataBinder.Eval(e.Row.DataItem, "work_master_id").ToString();
                string drpStatusValue = DataBinder.Eval(e.Row.DataItem, "status_master_id").ToString();

                if (drpWork.Items.FindByValue(drpWorkValue) != null)
                    drpWork.SelectedValue = drpWorkValue;

                if (drpStatus.Items.FindByValue(drpStatusValue) != null)
                    drpStatus.SelectedValue = drpStatusValue;
            }
        }

        protected void gvWorkRecord_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvWorkRecord.EditIndex = e.NewEditIndex;
            gvFill();

            GridViewRow row = gvWorkRecord.Rows[e.NewEditIndex];
            DropDownList drpStatus = (DropDownList)row.FindControl("drpStatus");

            ScriptManager.RegisterStartupScript(this, GetType(), "focus", "setTimeout(function(){ document.getElementById('" + drpStatus.ClientID + "').focus({preventScroll:true}); }, 100);", true);
        }

        protected void gvWorkRecord_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvWorkRecord.EditIndex = -1;
            gvFill();
        }

        protected void gvWorkRecord_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {

            try
            {
                GridViewRow row = gvWorkRecord.Rows[e.RowIndex];

                DataTable dt = new DataTable();

                // CUSTOMER
                dt.Columns.Add("customer_id");
                dt.Columns.Add("name");

                // CUSTOMER WORK
                dt.Columns.Add("work_id");
                dt.Columns.Add("work_master_id");
                dt.Columns.Add("status_master_id");
                dt.Columns.Add("application_id");
                dt.Columns.Add("total_amount");
                dt.Columns.Add("transaction_amount");

                DataRow dr = dt.NewRow();
                dr["customer_id"] = gvWorkRecord.DataKeys[e.RowIndex][0].ToString();
                dr["name"] = ((TextBox)row.FindControl("txtName")).Text.Trim();

                dr["work_id"] = gvWorkRecord.DataKeys[e.RowIndex][1].ToString();
                dr["work_master_id"] = ((DropDownList)row.FindControl("drpWork")).SelectedValue;
                dr["status_master_id"] = ((DropDownList)row.FindControl("drpStatus")).SelectedValue;
                dr["application_id"] = ((TextBox)row.FindControl("txtAplicationId")).Text.Trim();
                dr["total_amount"] = ((TextBox)row.FindControl("txtServiceCharge")).Text.Trim();
                dr["transaction_amount"] = ((TextBox)row.FindControl("txtReceviedAmount")).Text.Trim();

                dt.Rows.Add(dr);

                commanCode.sp_CrudDataEntry("UPDATE", dt);

                gvWorkRecord.EditIndex = -1;
                gvFill();
                commanCode.updateNotification(this.Page);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void gvWorkRecord_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string b_id = gvWorkRecord.DataKeys[e.RowIndex][0].ToString();
            string c_id = gvWorkRecord.DataKeys[e.RowIndex][1].ToString();
            string cw_id = gvWorkRecord.DataKeys[e.RowIndex][2].ToString();

            DataTable dt = new DataTable();
            dt.Columns.Add("bill_id");
            dt.Columns.Add("customer_id");
            dt.Columns.Add("work_id");

            DataRow dr = dt.NewRow();
            dr["bill_id"] = b_id;
            dr["customer_id"] = c_id;
            dr["work_id"] = cw_id;

            dt.Rows.Add(dr);

            commanCode.sp_CrudDataEntry("DELETE", dt);

            gvFill();
            commanCode.updateNotification(this.Page);
        }

        // USER DEFINE FUNCTION

        protected void gvFill()
        {
            string query = @"select
                                b.bill_id, b.bill_name,
                                c.customer_id, w.work_id, wm.work_master_id, s.status_master_id,
                                c.name, c.mobile,
                                wm.work,
                                s.status,
                                w.application_id, w.total_amount, w.received_amount, w.balance_amount, w.work_taken_date
                            from bill b
                            join customer c on b.bill_id = c.bill_id
                            join work w on c.customer_id = w.customer_id
                            join work_master wm on w.work_master_id = wm.work_master_id
                            join status_master s on w.status_master_id = s.status_master_id
                            where s.status_master_id = '1'
                            order by work_taken_date asc";

            commanCode.gvFill(gvWorkRecord, query);

            if (gvWorkRecord.DataSource == null)
            {
                lblMessage.Text = "Enter Records..";
            }
        }
    }
}
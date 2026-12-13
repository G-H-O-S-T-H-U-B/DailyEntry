using Dokaan.commanClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Dokaan.forms
{
    public partial class frmExpense : System.Web.UI.Page
    {

        public class validateForm
        {
            public decimal expense_amount { get; set; }
            public string expense_date { get; set; }
            public string expense_reason { get; set; }
            public string expense_mode { get; set; }
            public string message { get; private set; }

            public bool validate()
            {
                if (expense_amount <= 0)
                {
                    message = "Enter Valid Expense Amount";
                    return false;
                }
                if (expense_reason == "0")
                {
                    message = "Select Expense Reason";
                    return false;
                }
                if (string.IsNullOrEmpty(expense_date))
                {
                    message = "Select Expense date";
                    return false;
                }
                if (expense_mode == "0")
                {
                    message = "Select Expense Mode";
                    return false;
                }

                return true;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    txtDataDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                    txtExpenseAmount.Focus();
                    txtExpenseDate.Text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
                    initDropdown();
                    initGv();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void initDropdown()
        {
            try
            {
                if(!IsPostBack)
                {
                    string query = "select distinct reason from expense";
                    commanCode.drpfill(drpReason, query, "reason", "reason");
                }
            }
            catch
            {
                throw;
            }
        }

        protected void initGv()
        {
            try
            {
                string date = txtDataDate.Text.Trim();

                if (string.IsNullOrEmpty(date)) return;

                string query = $@"select * from expense where expense_date >= '{date} 00:00' and expense_date <= ' {date} 23:59' order by expense_date desc";

                DataTable dt = commanCode.getDataTable(query);
                if (dt != null)
                {
                    gvExpense.DataSource = dt;
                    gvExpense.DataBind();

                    if (gvExpense.FooterRow != null)
                    {

                        decimal totalCash = 0m;
                        decimal totalOnline = 0m;

                        foreach (DataRow row in dt.Rows)
                        {
                            string mode = row["expense_mode"]?.ToString().Trim() ?? string.Empty;
                            if (!decimal.TryParse(row["expense_amount"]?.ToString(), out decimal amount))
                                continue;

                            if (string.Equals(mode, "Cash", StringComparison.OrdinalIgnoreCase))
                            {
                                totalCash += amount;
                            }
                            else if (string.Equals(mode, "Online", StringComparison.OrdinalIgnoreCase))
                            {
                                totalOnline += amount;
                            }
                        }

                        Label lblCash = (Label)gvExpense.FooterRow.FindControl("lblCashTotal");
                        Label lblOnline = (Label)gvExpense.FooterRow.FindControl("lblOnlineTotal");
                        Label lblBothTotal = (Label)gvExpense.FooterRow.FindControl("lblBothTotal");

                        if (lblCash != null)
                            lblCash.Text = totalCash.ToString("N2");

                        if (lblOnline != null)
                            lblOnline.Text = totalOnline.ToString("N2");

                        if (lblBothTotal != null)
                            lblBothTotal.Text = (totalCash + totalOnline).ToString("N2");
                    }
                }
                else
                {
                    lblMessage.Text = "No Data found!";
                }
            }
            catch
            {
                throw;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string expense_reason = "";
                if (Request.Form[drpReason.UniqueID] != null)
                    expense_reason = Request.Form[drpReason.UniqueID].Trim();
                else if (drpReason.SelectedItem != null)
                    expense_reason = drpReason.SelectedValue.Trim();

                validateForm vf = new validateForm
                {
                    expense_amount = (!string.IsNullOrEmpty(txtExpenseAmount.Text)) ? Convert.ToDecimal(txtExpenseAmount.Text.Trim()) : 0,
                    //expense_reason = drpReason.SelectedItem.Text.Trim(), // wrong way
                    expense_reason = expense_reason,
                    expense_date = txtExpenseDate.Text.Trim(),
                    expense_mode = drpExpenseMode.SelectedValue.Trim()
                };

                if (vf.validate())
                {
                    saveAll();
                    btnBack_Click(sender, e);
                }
                else
                {
                    lblMessage.Text = vf.message;
                    if (vf.message.Contains("Amount")) txtExpenseAmount.Focus();
                    if (vf.message.Contains("Reason")) drpReason.Focus();
                    if (vf.message.Contains("Date")) txtExpenseDate.Focus();
                    if (vf.message.Contains("Mode")) drpExpenseMode.Focus();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("workEntry.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }


        protected void btnFilterByDate_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                initGv();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void saveAll()
        {
            try
            {
                //DataTable dt = new DataTable();
                //dt.Columns.Add("expense_amount");
                //dt.Columns.Add("expense_date");
                //dt.Columns.Add("reason");
                //dt.Columns.Add("expense_description");

                //DataRow dr = dt.NewRow();
                //updateAll(ref dr);
                //dt.Rows.Add(dr);
                
                string expense_reason = "";
                if (Request.Form[drpReason.UniqueID] != null)
                    expense_reason = Request.Form[drpReason.UniqueID].Trim();
                else if (drpReason.SelectedItem != null)
                    expense_reason = drpReason.SelectedValue.Trim();
                decimal amount = Convert.ToDecimal(txtExpenseAmount.Text);
                DateTime date = Convert.ToDateTime(txtExpenseDate.Text);
                string description = txtExpenseDescription.Text.Trim();
                string mode = drpExpenseMode.SelectedValue.Trim();
                
                crudExpense("INSERT", null, mode, expense_reason, amount, date, description);
                //commanCode.sp_CrudExpense("INSERT",dt);
            }
            catch
            {
                throw;
            }
        }

        protected void crudExpense(string crud, int? id = null, string mode = "", string reasone = "", decimal amount = 0, DateTime? date = null, string description = "")
        {
            using (SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["con"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_CrudExpense", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@crud", crud);
                    cmd.Parameters.AddWithValue("@expense_id", id);
                    cmd.Parameters.AddWithValue("@expense_amount", amount);
                    cmd.Parameters.AddWithValue("@reason", reasone);
                    cmd.Parameters.AddWithValue("@expense_date", date);
                    cmd.Parameters.AddWithValue("@expense_description", description);
                    cmd.Parameters.AddWithValue("@expense_mode", mode);

                    // The fix for the error in your screenshot:
                    //SqlParameter msgParam = new SqlParameter("@message", SqlDbType.VarChar, -1);
                    //msgParam.Direction = ParameterDirection.Output;
                    //cmd.Parameters.Add(msgParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    // Helpful for debugging:
                    //lblMessage.Text = msgParam.Value.ToString();
                }
            }
        }

        protected void updateAll(ref DataRow dr)
        {
            try
            {
                dr["expense_amount"] = txtExpenseAmount.Text.Trim();
                //dr["expense_date"] = Convert.ToString(Convert.ToDateTime(txtExpenseDate.Text).ToString("yyyy-MM-dd HH:mm:ss"));
                dr["expense_date"] = txtExpenseDate.Text;
                string expense_reason = "";
                if (Request.Form[drpReason.UniqueID] != null)
                    expense_reason = Request.Form[drpReason.UniqueID].Trim();
                else if (drpReason.SelectedItem != null)
                    expense_reason = drpReason.SelectedValue.Trim();
                dr["reason"] = expense_reason;
                dr["expense_description"] = txtExpenseDescription.Text.Trim();
            }
            catch
            {
                throw;
            }
        }

        protected void gvExpense_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                gvExpense.EditIndex = e.NewEditIndex;
                initGv();

                GridViewRow row = gvExpense.Rows[e.NewEditIndex];
                TextBox txtAmount = (TextBox)row.FindControl("txtAmount");
                ScriptManager.RegisterStartupScript(this, GetType(), "focus", "setTimeout(function(){ document.getElementById('" + txtAmount.ClientID + "').focus({preventScroll:true}); }, 100);", true);
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }
        protected void gvExpense_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                gvExpense.EditIndex = -1;
                initGv();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }
        protected void gvExpense_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvExpense.Rows[e.RowIndex];

                DataTable dt = new DataTable();

                dt.Columns.Add("expense_id");
                dt.Columns.Add("reason");
                dt.Columns.Add("expense_date");
                dt.Columns.Add("expense_description");
                dt.Columns.Add("expense_amount");
                dt.Columns.Add("expense_mode");

                DataRow dr = dt.NewRow();

                dr["expense_id"] = gvExpense.DataKeys[e.RowIndex][0].ToString();
                dr["reason"] = ((DropDownList)row.FindControl("drpReason")).SelectedItem.Text.Trim();
                DateTime getDate = Convert.ToDateTime(((TextBox)row.FindControl("txtEditExpenseDate")).Text);
                dr["expense_date"] = getDate.ToString("yyyy-MM-dd HH:mm:ss");
                dr["expense_description"] = ((TextBox)row.FindControl("txtDescription")).Text.Trim();
                dr["expense_amount"] = ((TextBox)row.FindControl("txtAmount")).Text.Trim();
                DropDownList drpEditExpenseMode = (DropDownList)row.FindControl("drpEditExpenseMode");
                dr["expense_mode"] = drpEditExpenseMode.SelectedValue.Trim();

                dt.Rows.Add(dr);

                if (string.IsNullOrEmpty(((TextBox)row.FindControl("txtAmount")).Text) || Convert.ToDecimal(((TextBox)row.FindControl("txtAmount")).Text) <= 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Amount Validation", "alert('Enter Valid Amount')", true);
                    gvExpense.EditIndex = -1;
                    initGv();
                    return;
                }

                if (string.IsNullOrEmpty(((TextBox)row.FindControl("txtEditExpenseDate")).Text))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Date Validation", "alert('Enter Valid Date')", true);
                    gvExpense.EditIndex = -1;
                    initGv();
                    return;
                }

                commanCode.sp_CrudExpense("UPDATE", dt);

                gvExpense.EditIndex = -1;

                initGv();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void gvExpense_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("expense_id");
                
                DataRow dr = dt.NewRow();
                dr["expense_id"] = gvExpense.DataKeys[e.RowIndex][0].ToString();
                
                dt.Rows.Add(dr);

                commanCode.sp_CrudExpense("DELETE", dt);

                initGv();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void gvExpense_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowState.HasFlag(DataControlRowState.Edit))
                {
                    DropDownList drpReason = (DropDownList)e.Row.FindControl("drpReason");
                    DropDownList drpEditExpenseMode = (DropDownList)e.Row.FindControl("drpEditExpenseMode");
                    TextBox txtEditExpenseDate = (TextBox)e.Row.FindControl("txtEditExpenseDate");

                    if (drpReason != null)
                    {
                        commanCode.drpfill(drpReason, $"select distinct reason from expense", "reason", "reason");
                    }
                    if (drpEditExpenseMode != null)
                    {
                        DataTable dt = commanCode.getDataTable($"SELECT expense_mode FROM expense WHERE expense_id = {DataBinder.Eval(e.Row.DataItem, "expense_id")}");
                        if (dt.Rows.Count == 1)
                        {
                            drpEditExpenseMode.SelectedValue = dt.Rows[0]["expense_mode"].ToString();
                        }
                    }

                    string drpReasonValue = DataBinder.Eval(e.Row.DataItem, "reason").ToString();
                    object createdAtObj = DataBinder.Eval(e.Row.DataItem, "expense_date");

                    if (createdAtObj != null && createdAtObj != DBNull.Value)
                    {
                        DateTime createdAt = Convert.ToDateTime(createdAtObj);
                        txtEditExpenseDate.Text = createdAt.ToString("yyyy-MM-ddTHH:mm");
                    }

                    if (drpReason.Items.FindByValue(drpReasonValue) != null)
                    {
                        drpReason.SelectedValue = drpReasonValue;
                    }
                }
            }
            catch(Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

    }
}
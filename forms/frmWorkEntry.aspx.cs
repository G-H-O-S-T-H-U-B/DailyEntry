using Dokaan.commanClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Dokaan.forms
{
    public partial class frmWorkEntry : System.Web.UI.Page
    {

        public class validateForm
        {
            public string billing_name { get; set; }
            public string work { get; set; }
            public string status { get; set; }
            public string paymentMode { get; set; }
            public string message { get; private set; }

            public bool validate(string addAmount)
            {
                if (string.IsNullOrEmpty(billing_name))
                {
                    message = "Enter Billing Name";
                    return false;
                }
                if (work == "Select")
                {
                    message = "Select Work";
                    return false;
                }
                if (status == "Select")
                {
                    message = "Select Status";
                    return false;
                }
                if (!string.IsNullOrEmpty(addAmount) && addAmount != "0")
                {
                    if (paymentMode == "0")
                    {
                        message = "Select Payment Mode";
                        return false;
                    }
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
                    lblTransactionError.Text = "";
                    string bill_id = Request.QueryString["bill_id"];
                    string c_id = Request.QueryString["c_id"];
                    string cw_id = Request.QueryString["cw_id"];
                    string from = Request.QueryString["from"];

                    ViewState["bill_id"] = bill_id;
                    ViewState["c_id"] = c_id;
                    ViewState["cw_id"] = cw_id;
                    ViewState["from"] = from;

                    txtBillingName.Focus();
                    initDropdown();

                    if (!string.IsNullOrEmpty(c_id) && !string.IsNullOrEmpty(cw_id) && !string.IsNullOrEmpty(bill_id))
                    {
                        readAll(c_id);
                        initGvTransaction(cw_id);
                    }
                    else
                    {
                        drpStatus.SelectedIndex = 1;
                        lblTransactionError.Text = "No Transaction History";
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "calcTotal", "calcTotal();", true);
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        // ==================================
        // INITIALIZATION FUNCTIONS START
        // ==================================

        protected void readAll(string c_id)
        {
            try
            {
                string query = @"select * 
                                from customer c
                                join bill b on b.bill_id = c.bill_id
                                join work w on w.customer_id = c.customer_id
                                left join agent a on a.agent_name = w.agent_name
                                join work_master wm on w.work_master_id = wm.work_master_id
                                left join transaction_master t on t.work_id = w.work_id
                                where c.customer_id = ";

                DataTable dt = commanCode.getDataTable(query + c_id);
                if (dt.Rows.Count > 0)
                {
                    drpBillId.SelectedValue = dt.Rows[0]["bill_id"].ToString();
                    txtBillingName.Text = dt.Rows[0]["bill_name"].ToString();
                    txtName.Text = dt.Rows[0]["name"].ToString();
                    txtMobile.Text = dt.Rows[0]["mobile"].ToString();
                    drpWork.SelectedValue = dt.Rows[0]["work_master_id"].ToString();
                    drpStatus.SelectedValue = dt.Rows[0]["status_master_id"].ToString();
                    txtApplicationId.Text = dt.Rows[0]["application_id"].ToString();
                    txtServiceCharge.Text = dt.Rows[0]["total_amount"].ToString();
                    txtReceivedAmount.Text = dt.Rows[0]["received_amount"].ToString();
                    txtProfit.Text = dt.Rows[0]["profit"].ToString();
                    txtFee.Text = dt.Rows[0]["fee"].ToString();
                    txtDescription.Text = dt.Rows[0]["description"].ToString();
                    drpAgent.SelectedValue = dt.Rows[0]["agent_id"].ToString();
                    //drpPayment.SelectedValue = dt.Rows[0]["mode"].ToString();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void initGvTransaction(string cw_id)
        {
            string query = $@"select w.received_amount, w.balance_amount, tm.transaction_master_id, tm.transaction_amount
                                , tm.transaction_date, tm.mode from work w
                                join transaction_master tm on w.work_id = tm.work_id
                                where w.work_id = {cw_id}
                                order by tm.transaction_date desc";
            DataTable dt = commanCode.getDataTable(query);
            if (dt.Rows.Count > 0)
            {
                gvTransaction.DataSource = dt;
                gvTransaction.DataBind();
            }
        }

        protected void initDropdown()
        {
            commanCode.drpfill(drpBillId, "select * from bill order by bill_id desc", "bill_id", "bill_id");
            commanCode.drpfill(drpStatus, "select * from status_master", "status_master_id", "status");
            commanCode.drpfill(drpAgent, "select * from agent order by agent_name", "agent_id", "agent_name", "2");
            commanCode.drpfill(drpWork, "select * from work_master order by work asc", "work_master_id", "work");
        }

        // ==================================
        // INITIALIZATION FUNCTIONS END
        // ==================================
        // ====================================================================
        // ==================================
        // CONTROLS EVENT FUNCTION START
        // ==================================

        protected void drpBillId_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBillingName.Text = "";
            txtName.Text = "";

            bool success = int.TryParse(drpBillId.SelectedItem.Text.Trim(), out int result);

            string query = string.Empty;
            if (success)
            {
                query = $@"select * from bill where bill_id = '{result}'";
            }
            else
            {
                return;
            }

            DataTable dt = commanCode.getDataTable(query);
            if (dt.Rows.Count == 1)
            {
                txtBillingName.Text = dt.Rows[0]["bill_name"].ToString();
                txtName.Text = dt.Rows[0]["bill_name"].ToString();
            }

            drpBillId.Focus();
        }

        protected void drpAgent_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (drpAgent.SelectedValue != "0")
                {
                    string agent_id = drpAgent.SelectedValue.Trim();
                    string query = $@"
                    select 
                        aw.agent_id, wm.work, wm.work_master_id from agent_work aw
                    join work_master wm on aw.work_master_id = wm.work_master_id where agent_id = {agent_id}
                    order by work asc";

                    drpWork.Items.Clear();
                    drpWork.Items.Add(new ListItem("Select", "0"));
                    commanCode.drpfill(drpWork, query, "work_master_id", "work");

                    drpAgent.Focus();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void drpWork_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (drpWork.SelectedValue != "0")
                {
                    string work_master_id = drpWork.SelectedValue.Trim();
                    string query = $@"select * from work_master where work_master_id = {work_master_id}";

                    DataTable dt = commanCode.getDataTable(query);
                    if (dt.Rows.Count == 1)
                    {
                        txtServiceCharge.Text = dt.Rows[0]["service_charge"].ToString();
                        txtFee.Text = dt.Rows[0]["fee"].ToString();
                        if (dt.Rows[0]["default_status"] != DBNull.Value) { drpStatus.SelectedValue = dt.Rows[0]["default_status"].ToString(); }
                    }
                    drpWork.Focus();
                }
                else
                {
                    txtServiceCharge.Text = "0";
                    txtFee.Text = "0";
                    drpStatus.SelectedValue = "0";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void updateAll(ref DataRow dr)
        {
            if (drpBillId.SelectedIndex == 0)
            {
                dr["bill_name"] = txtBillingName.Text.Trim();
            }
            else
            {
                dr["bill_id"] = drpBillId.SelectedItem.Text.Trim();
                dr["bill_name"] = txtBillingName.Text.Trim();
            }

            if (!string.IsNullOrEmpty((string)ViewState["c_id"]))
            {
                dr["customer_id"] = ViewState["c_id"].ToString();
            }
            dr["name"] = txtName.Text.Trim();
            dr["mobile"] = txtMobile.Text.Trim();

            if (!string.IsNullOrEmpty((string)ViewState["c_id"]))
            {
                dr["work_id"] = ViewState["cw_id"].ToString();
            }
            dr["work"] = drpWork.SelectedItem.Text.Trim();
            dr["work_master_id"] = drpWork.SelectedValue;
            dr["status"] = drpStatus.SelectedItem.Text.Trim();
            dr["status_master_id"] = drpStatus.SelectedValue;
            dr["application_id"] = txtApplicationId.Text.Trim();
            dr["total_amount"] = txtServiceCharge.Text.Trim();
            dr["received_amount"] = txtAddAmount.Text.Trim();
            if (string.IsNullOrEmpty((string)ViewState["c_id"]))
            {
                dr["work_taken_date"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
            dr["fee"] = txtFee.Text.Trim();
            dr["description"] = txtDescription.Text.Trim();
            dr["agent_name"] = drpAgent.SelectedItem.Text.Trim();

            //dr["fee_mode"] = drpFeeMode.SelectedValue.Trim();
            //dr["isFeeDeducted"] = chkIsFeeDeducted.Checked;
            //if (string.IsNullOrEmpty((string)ViewState["c_id"]))
            //{
            //    dr["feeDeduct_Date"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            //}

            if (!string.IsNullOrEmpty((string)ViewState["c_id"]))
            {
                dr["transaction_master_id"] = ViewState["cw_id"].ToString(); // To be continue
            }
            dr["mode"] = drpPayment.SelectedItem.Text.Trim();
            dr["transaction_amount"] = txtAddAmount.Text.Trim();
            dr["transaction_date"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        protected DataTable makeDataTable()
        {
            DataTable dt = new DataTable();
            //if (ViewState["gvWorkRecord"] != null)
            //{
            //    dt = (DataTable)ViewState["gvWorkRecord"];
            //}
            //else
            //{
                // BILLING - DETAIL
                dt.Columns.Add("bill_id");
                dt.Columns.Add("bill_name");

                // CUSTOMER
                dt.Columns.Add("customer_id");
                dt.Columns.Add("name");
                dt.Columns.Add("mobile");

                // CUSTOMER WORK
                dt.Columns.Add("work_id");
                dt.Columns.Add("work");
                dt.Columns.Add("work_master_id");
                dt.Columns.Add("status");
                dt.Columns.Add("status_master_id");
                dt.Columns.Add("application_id");
                dt.Columns.Add("total_amount");
                dt.Columns.Add("received_amount");
                dt.Columns.Add("work_taken_date");
                dt.Columns.Add("fee");
                dt.Columns.Add("description");
                dt.Columns.Add("agent_name");
                //dt.Columns.Add("feeMode");
                //dt.Columns.Add("isFeeDeducted");
                //dt.Columns.Add("feeDeduct_Date");

                // TRANSACTION
                dt.Columns.Add("transaction_master_id");
                dt.Columns.Add("mode");
                dt.Columns.Add("transaction_amount");
                dt.Columns.Add("transaction_date");
            //}

            DataRow dr = dt.NewRow();
            updateAll(ref dr);
            dt.Rows.Add(dr);

            //ViewState["gvWorkRecord"] = dt;

            return dt;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                validateForm vf = new validateForm
                {
                    billing_name = txtBillingName.Text.Trim(),
                    work = drpWork.SelectedItem.Text.Trim(),
                    status = drpStatus.SelectedItem.Text.Trim(),
                    paymentMode = drpPayment.SelectedItem.Text.Trim()
                };

                if (vf.validate(txtAddAmount.Text.Trim()))
                {
                    DataTable dt = makeDataTable();
                    gvWorkRecord.DataSource = dt;
                    gvWorkRecord.DataBind();
                }
                else
                {
                    //string script = $"alert('{vf.message}')";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
                    lblMessage.Text = vf.message;
                    //if (vf.message.Contains("Billing")) txtBillingName.Focus();
                    if (vf.message.Contains("Work")) drpWork.Focus();
                    if (vf.message.Contains("Status")) drpStatus.Focus();
                    if (vf.message.Contains("Payment")) drpPayment.Focus();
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
                ScriptManager.RegisterStartupScript(this, GetType(), "Checking", "check()", true);

                validateForm vf = new validateForm
                {
                    billing_name = txtBillingName.Text.Trim(),
                    work = drpWork.SelectedItem.Text.Trim(),
                    status = drpStatus.SelectedItem.Text.Trim(),
                    paymentMode = drpPayment.SelectedValue.Trim()
                };

                DataTable dt = makeDataTable();

                if (vf.validate(txtAddAmount.Text.Trim()))
                {
                    if (string.IsNullOrEmpty((string)ViewState["c_id"]))
                    {
                        commanCode.sp_CrudDataEntry("INSERT", dt);
                    }
                    else
                    {
                        commanCode.sp_CrudDataEntry("UPDATE", dt);
                    }
                    btnBack_Click(sender, e);
                }
                else
                {
                    lblMessage.Text = vf.message;
                    if (vf.message.Contains("Work")) drpWork.Focus();
                    if (vf.message.Contains("Status")) drpStatus.Focus();
                    if (vf.message.Contains("Payment")) drpPayment.Focus();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty((string)ViewState["from"]))
            {
                Response.Redirect("workEntry.aspx", false);
            }
            else
            {
                Response.Redirect(ViewState["from"].ToString());
            }
        }

        // ==================================
        // CONTROLS FUNCTION END
        // ==================================       
        // ==================================================================== //
        // ==================================
        // GV TRANSACTION FUNCTION START
        // ==================================

        protected void gvTransaction_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {

                gvTransaction.EditIndex = e.NewEditIndex;
                string query = $@"select w.received_amount, w.balance_amount, tm.transaction_master_id, tm.transaction_amount
                                , tm.transaction_date, tm.mode from work w
                                join transaction_master tm on w.work_id = tm.work_id
                                where w.work_id = {ViewState["cw_id"].ToString()}
                                order by tm.transaction_date desc";

                DataTable dt = commanCode.getDataTable(query);
                gvTransaction.DataSource = dt;
                gvTransaction.DataBind();

                //GridViewRow row = gvTransaction.Rows[e.NewEditIndex];
                //TextBox txtName = (TextBox)row.FindControl("txtName");
                //ScriptManager.RegisterStartupScript(this, GetType(), "focus", "setTimeout(function(){ document.getElementById('" + txtName.ClientID + "').focus({preventScroll:true}); }, 100);", true);

            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void gvTransaction_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                gvTransaction.EditIndex = -1;

                string query = $@"select w.received_amount, w.balance_amount, tm.transaction_master_id, tm.transaction_amount
                                , tm.transaction_date, tm.mode from work w
                                join transaction_master tm on w.work_id = tm.work_id
                                where w.work_id = {ViewState["cw_id"].ToString()}
                                order by tm.transaction_date desc";

                DataTable dt = commanCode.getDataTable(query);
                gvTransaction.DataSource = dt;
                gvTransaction.DataBind();

            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void gvTransaction_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvTransaction.Rows[e.RowIndex];

                int id = Convert.ToInt32(gvTransaction.DataKeys[e.RowIndex].Value);
                string mode = e.NewValues["mode"]?.ToString();
                decimal amount = Convert.ToDecimal(e.NewValues["transaction_amount"]);
                DateTime date = Convert.ToDateTime(e.NewValues["transaction_date"]);

                //string formattedDate = date.ToString("yyyy-MM-dd HH:mm:ss");

                crudTransaction("UPDATE", id, mode, amount, date);

                gvTransaction.EditIndex = -1;

                string query = $@"select w.received_amount, w.balance_amount, tm.transaction_master_id, tm.transaction_amount
                                , tm.transaction_date, tm.mode from work w
                                join transaction_master tm on w.work_id = tm.work_id
                                where w.work_id = {ViewState["cw_id"].ToString()}
                                order by tm.transaction_date desc";

                DataTable dt = commanCode.getDataTable(query);
                gvTransaction.DataSource = dt;
                gvTransaction.DataBind();

                mainUpdatePanel.Update(); // WILL UPDATE ALL FIELDS WHEN TRANSACTION MODAL FIRE UPDATE EVENT SUCCESSFULLY
                readAll(ViewState["cw_id"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "calcTotal", "calcTotal();", true);
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void gvTransaction_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                GridViewRow row = gvTransaction.Rows[e.RowIndex];

                int id = Convert.ToInt32(gvTransaction.DataKeys[e.RowIndex].Value);

                crudTransaction("DELETE", id, null, 0, null);

                string query = $@"select w.received_amount, w.balance_amount, tm.transaction_master_id, tm.transaction_amount
                                , tm.transaction_date, tm.mode from work w
                                join transaction_master tm on w.work_id = tm.work_id
                                where w.work_id = {ViewState["cw_id"].ToString()}
                                order by tm.transaction_date desc";

                DataTable dt = commanCode.getDataTable(query);
                gvTransaction.DataSource = dt;
                gvTransaction.DataBind();

                mainUpdatePanel.Update(); // WILL UPDATE ALL FIELDS WHEN TRANSACTION MODAL FIRE UPDATE EVENT SUCCESSFULLY
                readAll(ViewState["cw_id"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "calcTotal", "calcTotal();", true);
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        protected void crudTransaction(string crud, int id, string mode = "", decimal amount = 0, DateTime? date = null)
        {
            using (SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["con"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_crudTransaction", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@crud", crud);
                    cmd.Parameters.AddWithValue("@work_id", ViewState["cw_id"].ToString());
                    cmd.Parameters.AddWithValue("@transaction_master_id", id);
                    cmd.Parameters.AddWithValue("@mode", mode);
                    cmd.Parameters.AddWithValue("@transaction_amount", amount);
                    cmd.Parameters.AddWithValue("@transaction_date", date);

                    // The fix for the error in your screenshot:
                    SqlParameter msgParam = new SqlParameter("@message", SqlDbType.VarChar, -1);
                    msgParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(msgParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    // Helpful for debugging:
                    lblMessage.Text = msgParam.Value.ToString();
                }
            }
        }

        // ==================================
        // GV TRANSACTION FUNCTION END
        // ==================================

        public decimal GetBalance(object totalAmount, object receivedAmount)
        {
            decimal total = 0;
            decimal received = 0;

            if (totalAmount != null && totalAmount != DBNull.Value)
            {
                decimal.TryParse(totalAmount.ToString(), out total);
            }

            if (receivedAmount != null && receivedAmount != DBNull.Value)
            {
                decimal.TryParse(receivedAmount.ToString(), out received);
            }

            return total - received;
        }

        
    }
}
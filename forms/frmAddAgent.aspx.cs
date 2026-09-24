using Dokaan.commanClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Dokaan.forms
{
    public partial class frmAddAgent : System.Web.UI.Page
    {
        public class validateForm
        {
            public string agent_name { get; set; }
            public string agent_mobile { get; set; }
            public string message { get; private set; }

            public bool validate()
            {
                if (string.IsNullOrEmpty(agent_name))
                {
                    message = "Enter Agent Name";
                    return false;
                }
                if (string.IsNullOrEmpty(agent_mobile))
                {
                    message = "Enter Agent Mobile";
                    return false;
                }

                return true;
            }
        }

        static string conStr = System.Configuration.ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    txtAgentName.Focus();

                    string agent_id = Request.QueryString["agent_id"];
                    string from = Request.QueryString["fm"];

                    ViewState["agent_id"] = agent_id;
                    ViewState["fm"] = from;

                    initGrid();

                    if (!string.IsNullOrEmpty(agent_id))
                    {
                        readAll(agent_id);
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        private void readAll(string agent_id)
        {
            try
            {
                string query = $@"select * 
                                from
                                agent a
                                join agent_work aw on a.agent_id = aw.agent_id
                                where a.agent_id = {agent_id}";

                DataTable dt = commanCode.getDataTable(query);
                if (dt.Rows.Count > 0)
                {
                    ViewState["readAllDataTable"] = dt;

                    txtAgentName.Text = dt.Rows[0]["agent_name"].ToString();
                    txtAgentMobile.Text = dt.Rows[0]["agent_mobile"].ToString();
                    readWork(dt);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void readWork(DataTable dt)
        {
            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int work_master_id = Convert.ToInt32(dt.Rows[i]["work_master_id"]);

                    foreach (GridViewRow row in gvWorkMaster.Rows)
                    {
                        int gvWorkMasterId = Convert.ToInt32(gvWorkMaster.DataKeys[row.RowIndex]["work_master_id"]);

                        if (work_master_id == gvWorkMasterId)
                        {
                            CheckBox chk = (CheckBox)row.FindControl("chkWork");

                            if (chk != null)
                            {
                                chk.Checked = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void initGrid()
        {
            try
            {
                string query = "select * from work_master order by work";
                DataTable dt = commanCode.getDataTable(query);
                gvWorkMaster.DataSource = dt;
                gvWorkMaster.DataBind();

                // THIS IS WHAT GENERATES THE <thead> TAG:
                if (gvWorkMaster.Rows.Count > 0)
                {
                    gvWorkMaster.HeaderRow.TableSection = TableRowSection.TableHeader;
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
                string back = Request.QueryString["fm"];
                if (string.IsNullOrEmpty(back))
                    Response.Redirect("addAgent.aspx");
                else
                    Response.Redirect(back);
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
                int agent_id_insert = 0;
                int agent_work_id_insert = 0;
                int agent_id_update = 0;
                int agent_work_id_update = 0;

                DataTable dt = new DataTable();
                dt.Columns.Add("agent_work_id");
                dt.Columns.Add("work_master_id");
                dt.Columns.Add("agent_id");

                validateForm vf = new validateForm
                {
                    agent_name = txtAgentName.Text.Trim(),
                    agent_mobile = txtAgentMobile.Text.Trim(),
                };

                if (vf.validate())
                {
                    if (ViewState["agent_id"] != null)  // UPDATE
                    {
                        agent_id_insert = Convert.ToInt32(ViewState["agent_id"]);
                        agent_work_id_insert = commanCode.getMaxValuePlus1("agent_work_id", "agent_work");
                        getCheckedWorkIds(ref dt, agent_id_insert, agent_work_id_insert);

                        commanCode.sp_CrudAgent("UPDATE", agent_id_insert, txtAgentName.Text.Trim(), txtAgentMobile.Text.Trim(), dt);
                        //if(ViewState["readAllDataTable"] != null) commanCode.updateFolder((DataTable)ViewState["readAllDataTable"], dt);
                        ScriptManager.RegisterStartupScript(this, GetType(), "SuccessInsertMessage", "alert('Agent Details Updated Successfully')", true);
                    }
                    else // INSERT
                    {
                        agent_id_update = commanCode.getMaxValuePlus1("agent_id", "agent");
                        agent_work_id_update = commanCode.getMaxValuePlus1("agent_work_id", "agent_work");
                        getCheckedWorkIds(ref dt, agent_id_update, agent_work_id_update);

                        commanCode.sp_CrudAgent("INSERT", agent_id_update, txtAgentName.Text.Trim(), txtAgentMobile.Text.Trim(), dt);
                        //commanCode.createFolder(dt);
                        ScriptManager.RegisterStartupScript(this, GetType(), "SuccessUpdateMessage", "alert('Agent Details Updated Successfully')", true);
                    }
                }
                else
                {
                    lblMessage.Text = vf.message;
                    if (vf.message.Contains("Name")) txtAgentName.Focus();
                    if (vf.message.Contains("Mobile")) txtAgentMobile.Focus();
                }

                initGrid(); // Calling this to prevent js searching error alert box
                if (ViewState["agent_id"] != null)
                    readAll(agent_id_insert.ToString());
                else
                    readAll(agent_id_update.ToString());
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        private void getCheckedWorkIds(ref DataTable dt, int agent_id, int agent_work_id)
        {
            try
            {
                int agent_work_id_type = agent_work_id;

                foreach (GridViewRow row in gvWorkMaster.Rows)
                {
                    CheckBox chk = (CheckBox)row.FindControl("chkWork");

                    if (chk != null && chk.Checked)
                    {
                        int workMasterId = Convert.ToInt32(gvWorkMaster.DataKeys[row.RowIndex]["work_master_id"]);

                        DataRow dr = dt.NewRow();
                        dr["agent_work_id"] = agent_work_id_type;
                        dr["work_master_id"] = workMasterId;
                        dr["agent_id"] = agent_id;

                        dt.Rows.Add(dr);

                        agent_work_id_type++;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
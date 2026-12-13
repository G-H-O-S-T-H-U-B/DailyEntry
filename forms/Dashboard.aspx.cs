using Dokaan.commanClass;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient; // for json conversion
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Channels;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Dokaan.forms
{

    public partial class Dashboard : System.Web.UI.Page
    {
        static string conStr = System.Configuration.ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                    initBalGv();
                    initDashboard(txtDate.Text);
                    dailyTransactionChart(txtDate.Text);
                    dailyExpense(txtDate.Text);
                    topWorkChart(txtDate.Text);
                    dailyProfit(txtDate.Text);
                }
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        protected void btnDate_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                string date = txtDate.Text;

                if (string.IsNullOrEmpty(date)) return;

                initDashboard(date);
                dailyTransactionChart(date);
                dailyExpense(date);
                topWorkChart(date);
                dailyProfit(date);
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        protected void initBalGv()
        {
            try
            {
                string query = $@"select
                                    b.bill_id, b.bill_name,
                                    c.customer_id, w.work_id, wm.work_master_id, s.status_master_id,
                                    c.name, c.mobile,
                                    wm.work,
                                    s.status,
                                    w.application_id, w.total_amount, w.received_amount, w.balance_amount, w.work_taken_date, w.agent_name
                                from bill b 
                                join customer c on b.bill_id = c.bill_id
                                join work w on c.customer_id = w.customer_id
                                join work_master wm on w.work_master_id = wm.work_master_id
                                join status_master s on w.status_master_id = s.status_master_id
                                where w.balance_amount > 0
                                order by work_taken_date desc";

                DataTable dt = commanCode.getDataTable(query);
                gvBalance.DataSource = dt;
                gvBalance.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void initDashboard(string date)
        {
            try
            {
                DateTime selectedDate = DateTime.ParseExact(txtDate.Text.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

                DateTime startDate = new DateTime(selectedDate.Year, selectedDate.Month, 1);
                DateTime endDate = startDate.AddMonths(1).AddDays(-1);

                string sDate = startDate.ToString("yyyy-MM-dd") + " 00:00";
                string eDate = endDate.ToString("yyyy-MM-dd") + " 23:59";

                if (string.IsNullOrEmpty(sDate) || string.IsNullOrEmpty(eDate)) return;

                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_DashboardData", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@from_date", sDate);
                        cmd.Parameters.AddWithValue("@to_date", eDate);
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                        }
                    }
                }

                if (dt.Rows.Count > 0 && dt != null)
                {
                    // TURN OVER
                    decimal turnOverCash = Convert.ToDecimal(dt.Rows[1]["Cash"].ToString());
                    decimal turnOverOnline = Convert.ToDecimal(dt.Rows[1]["Online"].ToString());
                    decimal turnOver = turnOverCash + turnOverOnline;

                    lblTurnOverCash.Text = turnOverCash.ToString();
                    lblTurnOverOnline.Text = turnOverOnline.ToString();
                    lblTurnOver.Text = turnOver.ToString();

                    // PROFIT
                    decimal profitCash = Convert.ToDecimal(dt.Rows[1]["Cash"].ToString()) - Convert.ToDecimal(dt.Rows[0]["Cash"].ToString());
                    decimal profitOnline = Convert.ToDecimal(dt.Rows[1]["Online"].ToString()) - (Convert.ToDecimal(dt.Rows[0]["Online"].ToString()) + Convert.ToDecimal(dt.Rows[2]["Fee_Online"].ToString()));
                    decimal profit = profitCash + profitOnline;

                    lblProfitCash.Text = profitCash.ToString();
                    lblProfitOnline.Text = profitOnline.ToString();
                    lblProfile.Text = profit.ToString();

                    // BALANCE
                    decimal balance = Convert.ToDecimal(dt.Rows[2]["Online"].ToString());

                    lblBalance.Text = balance.ToString();

                    // EXPENCE ( CURRENTLY SHOWING TRANSACTION INSTEAD OF EXPENCE )
                    decimal expenceCash = Convert.ToDecimal(dt.Rows[0]["Cash"].ToString());
                    decimal expenceOnline = Convert.ToDecimal(dt.Rows[0]["Online"].ToString());
                    decimal expence = expenceCash + expenceOnline;

                    lblExpenceCash.Text = expenceCash.ToString();
                    lblExpenceOnline.Text = expenceOnline.ToString();
                    lblExpence.Text = expence.ToString();
                }
                else
                {
                    clearFields();
                    lblError.Text = "No Data Available for this month";
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void dailyTransactionChart(string date)
        {
            try
            {
                DateTime selectedDate = DateTime.ParseExact(txtDate.Text.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

                DateTime startDate = new DateTime(selectedDate.Year, selectedDate.Month, 1);
                DateTime endDate = startDate.AddMonths(1);

                string sDate = startDate.ToString("yyyy-MM-dd");
                string eDate = endDate.ToString("yyyy-MM-dd");

                string query = $@"
                select sum(transaction_amount) as amount, cast(transaction_date as date) as date from transaction_master
                where transaction_date >= '{sDate}' and transaction_date <= '{eDate}'
                group by cast(transaction_date as date)";

                DataTable dt = commanCode.getDataTable(query);

                List<string> workList = new List<string>();
                List<decimal> amountList = new List<decimal>();

                foreach (DataRow row in dt.Rows)
                {
                    workList.Add(row["date"].ToString().TrimEnd('0', ':'));
                    amountList.Add(Convert.ToDecimal(row["amount"]));
                }

                // Convert lists to JSON strings
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string workJson = serializer.Serialize(workList);     // X-axis categories (Labels)
                string amountJson = serializer.Serialize(amountList); // Y-axis values (Data)

                // Register Chart.js initialization script
                string chartScript = $@"
                const ctx = document.getElementById('myLineChart').getContext('2d');
            
                // Destroy existing instance if re-rendering on PostBack
                if (window.myLineChartInstance) {{
                    window.myLineChartInstance.destroy();
                }}

                window.myLineChartInstance = new Chart(ctx, {{
                    type: 'line',
                    data: {{
                        labels: {workJson}, // Sets work names on X-axis
                        datasets: [{{
                            label: 'Daily Transaction',
                            data: {amountJson}, // Sets total amounts on Y-axis
                            borderColor: '#6e8cfb',
                            backgroundColor: '#6e8cfb4f',
                            borderWidth: 2,
                            fill: true,
                            tension: 0.0
                        }}]
                    }},
                    options: {{
                        responsive: true,
                        maintainAspectRatio: false,
                        scales: {{
                            y: {{
                                beginAtZero: true
                            }},
                            x: {{
                                ticks: {{
                                    font: {{
                                        size: 10 
                                    }}
                                }}
                            }}
                        }}
                    }}
                }});";

                ScriptManager.RegisterStartupScript(this, GetType(), "initMyLineChart", chartScript, true);
            }
            catch (Exception ex)
            {
                // Handle or log exception
                ScriptManager.RegisterStartupScript(this, GetType(), "initMyLineChartError", $"alert('{ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        protected void dailyExpense(string date)
        {
            try
            {
                DateTime selectedDate = DateTime.ParseExact(txtDate.Text.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

                DateTime startDate = new DateTime(selectedDate.Year, selectedDate.Month, 1);
                DateTime endDate = startDate.AddMonths(1);

                string sDate = startDate.ToString("yyyy-MM-dd");
                string eDate = endDate.ToString("yyyy-MM-dd");


                string query = $@"
                select sum(expense_amount) as amount, cast(expense_date as date) as date from expense
                where expense_date >= '{sDate}' and expense_date <= '{eDate}'
                group by cast(expense_date as date)";

                DataTable dt = commanCode.getDataTable(query);

                List<string> workList = new List<string>();
                List<decimal> amountList = new List<decimal>();

                foreach (DataRow row in dt.Rows)
                {
                    workList.Add(row["date"].ToString().TrimEnd('0', ':'));
                    amountList.Add(Convert.ToDecimal(row["amount"]));
                }

                // Convert lists to JSON strings
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string workJson = serializer.Serialize(workList);     // X-axis categories (Labels)
                string amountJson = serializer.Serialize(amountList); // Y-axis values (Data)

                // Register Chart.js initialization script
                string chartScript = $@"
                const cetx = document.getElementById('dailyExpenseChart').getContext('2d');
            
                // Destroy existing instance if re-rendering on PostBack
                if (window.dailyExpenseChartInstance) {{
                    window.dailyExpenseChartInstance.destroy();
                }}

                window.dailyExpenseChartInstance = new Chart(cetx, {{
                    type: 'line',
                    data: {{
                        labels: {workJson}, // Sets work names on X-axis
                        datasets: [{{
                            label: 'Daily Expense',
                            data: {amountJson}, // Sets total amounts on Y-axis
                            borderColor: '#dc6161',
                            backgroundColor: '#dc616140',
                            borderWidth: 2,
                            fill: true,
                            tension: 0.0
                        }}]
                    }},
                    options: {{
                        responsive: true,
                        maintainAspectRatio: false,
                        scales: {{
                            y: {{
                                beginAtZero: true
                            }},
                            x: {{
                                ticks: {{
                                    font: {{
                                        size: 10 
                                    }}
                                }}
                            }}
                        }}
                    }}
                }});";

                ScriptManager.RegisterStartupScript(this, GetType(), "dailyExpenseChart", chartScript, true);
            }
            catch (Exception ex)
            {
                // Handle or log exception
                ScriptManager.RegisterStartupScript(this, GetType(), "dailyExpenseChartError", $"alert('{ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        protected void dailyProfit(string date)
        {
            try
            {
                DateTime selectedDate = DateTime.ParseExact(txtDate.Text.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

                DateTime startDate = new DateTime(selectedDate.Year, selectedDate.Month, 1);
                DateTime endDate = startDate.AddMonths(1);

                string sDate = startDate.ToString("yyyy-MM-dd");
                string eDate = endDate.ToString("yyyy-MM-dd");

                string query = $@"
                with abc as (
                    select
                        sum(profit) as profit,
                        cast(work_taken_date as date) as date
                    from work
                    where work_taken_date >= '{sDate}'
                        and work_taken_date <  '{eDate}'
                    group by cast(work_taken_date as date)
                ),
                xyz as (
                    select
                        sum(expense_amount) as expense,
                        cast(expense_date as date) as date
                    from expense
                    where expense_date >= '{sDate}'
                        and expense_date <  '{eDate}'
                    group by cast(expense_date as date)
                )
                select
                    coalesce(a.date, b.date) as date,
                    coalesce(a.profit, 0) as profit,
                    coalesce(b.expense, 0) as expense,
                    coalesce(a.profit, 0) - coalesce(b.expense, 0) as amount
                from abc a
                full outer join xyz b
                    on a.date = b.date
                order by date;";

                DataTable dt = commanCode.getDataTable(query);

                List<string> dateList = new List<string>();
                List<decimal> amountList = new List<decimal>();

                foreach (DataRow row in dt.Rows)
                {
                    dateList.Add(row["date"].ToString().TrimEnd('0', ':'));
                    amountList.Add(Convert.ToDecimal(row["amount"]));
                }

                // Convert lists to JSON strings
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string dateJson = serializer.Serialize(dateList);     // X-axis categories (Labels)
                string amountJson = serializer.Serialize(amountList); // Y-axis values (Data)

                // Register Chart.js initialization script
                string chartScript = $@"
                const ceetx = document.getElementById('profitChart').getContext('2d');
            
                // Destroy existing instance if re-rendering on PostBack
                if (window.profitChartInstance) {{
                    window.profitChartInstance.destroy();
                }}

                window.profitChartInstance = new Chart(ceetx, {{
                    type: 'line',
                    data: {{
                        labels: {dateJson}, // Sets dates on X-axis
                        datasets: [{{
                            label: 'Profit',
                            data: {amountJson}, // Sets total amounts on Y-axis
                            borderColor: 'rgba(75, 192, 192, 1)',
                            backgroundColor: 'rgba(75, 192, 192, 0.2)',
                            borderWidth: 2,
                            fill: true,
                            tension: 0.0
                        }}]
                    }},
                    options: {{
                        responsive: true,
                        maintainAspectRatio: false,
                        scales: {{
                            y: {{
                                beginAtZero: true
                            }},
                            x: {{
                                ticks: {{
                                    font: {{
                                        size: 10 
                                    }}
                                }}
                            }}
                        }}
                    }}
                }});";

                ScriptManager.RegisterStartupScript(this, GetType(), "dailyProfitChart", chartScript, true);
            }
            catch (Exception ex)
            {
                // Handle or log exception
                ScriptManager.RegisterStartupScript(this, GetType(), "dailyProfitChartError", $"alert('{ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        protected void topWorkChart(string date)
        {
            try
            {
                DateTime selectedDate = DateTime.ParseExact(txtDate.Text.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

                DateTime startDate = new DateTime(selectedDate.Year, selectedDate.Month, 1);
                DateTime endDate = startDate.AddMonths(1);

                string sDate = startDate.ToString("yyyy-MM-dd");
                string eDate = endDate.ToString("yyyy-MM-dd");

                string query = $@"
                    SELECT 
                        TOP 10
                    work,
                    SUM(profit) AS amount
                    FROM work w
                    JOIN work_master wm ON w.work_master_id = wm.work_master_id
                    WHERE work_taken_date >= '{sDate}' AND work_taken_date <= '{eDate}'
                    GROUP BY work
                    ORDER BY amount DESC";

                DataTable dt = commanCode.getDataTable(query);

                if (dt.Rows.Count > 0)
                {
                    List<string> workList = new List<string>();
                    List<decimal> amountList = new List<decimal>();

                    foreach (DataRow row in dt.Rows)
                    {
                        workList.Add(row["work"].ToString());
                        amountList.Add(Convert.ToDecimal(row["amount"]));
                    }

                    // Convert lists to JSON strings
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    string workJson = serializer.Serialize(workList);     // X-axis categories (Labels)
                    string amountJson = serializer.Serialize(amountList); // Y-axis values (Data)

                    // Register Chart.js initialization script for Bar Chart
                    string chartScript = $@"
                    const topWorksChart = document.getElementById('topWorkChart').getContext('2d');
        
                    // Destroy existing instance on PostBack updates
                    if (window.topWorkChartInstance) {{
                        window.topWorkChartInstance.destroy();
                    }}

                    window.topWorkChartInstance = new Chart(topWorksChart, {{
                        type: 'bar',
                        data: {{
                            labels: {workJson},
                            datasets: [{{
                                label: 'Collected',
                                data: {amountJson},
                                backgroundColor: 'rgba(54, 162, 235, 0.7)', // Single blue bar color
                                borderColor: 'rgba(54, 162, 235, 1)',
                                borderWidth: 1
                            }}]
                        }},
                        options: {{
                            responsive: true,
                            maintainAspectRatio: false,
                            plugins: {{
                                legend: {{
                                    display: true,
                                    position: 'top'
                                }}
                            }},
                            scales: {{
                                y: {{
                                    beginAtZero: true
                                }},
                                x: {{
                                    ticks: {{
                                        maxRotation: 45,
                                        minRotation: 0,
                                        font: {{
                                            size: 10 
                                        }}
                                    }}
                                }}
                            }}
                        }}
                    }});";

                    ScriptManager.RegisterStartupScript(this, GetType(), "topWorkChart", chartScript, true);
                }
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        protected void clearFields()
        {
            lblTurnOver.Text = "";
            lblTurnOverCash.Text = "";
            lblTurnOverOnline.Text = "";

            lblProfile.Text = "";
            lblProfitCash.Text = "";
            lblProfitOnline.Text = "";

            lblBalance.Text = "";

            lblExpence.Text = "";
            lblExpenceCash.Text = "";
            lblExpenceOnline.Text = "";

            lblError.Text = "";
        }


    }
}
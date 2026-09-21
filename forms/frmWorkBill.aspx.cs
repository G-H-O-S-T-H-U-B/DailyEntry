using Dokaan.commanClass;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Dokaan.forms
{
    public partial class frmWorkBill : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    string bill_id = Request.QueryString["bill_id"];
                    string fromDate = Request.QueryString["fromDate"];
                    string toDate = Request.QueryString["toDate"];
                    if (!string.IsNullOrEmpty(bill_id))
                    {
                        PrintCustomerBill(bill_id);
                    }
                    if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                    {
                        PrintDailyPL(fromDate, toDate);
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Error Message", $"alert('{ex.Message}')", true);
            }
        }


        private void PrintDailyPL(string fromDate, string toDate)
        {
            try
            {
                //1.Fetch data
                string query = $@"select * from vw_DailyPL 
                                where [date] >= '{fromDate}' and [date] <= '{toDate}'
                                ORDER BY [date] desc";
                                //ORDER BY COALESCE(CAST(work_taken_date AS DATE), CAST(expense_date AS DATE)) DESC";

                DataTable dtBillData = commanCode.getDataTable(query);

                // 2. Set up the local report engine programmatically
                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/rdlc/rptDailyPL.rdlc");

                ReportDataSource rds = new ReportDataSource("dsDailyPL", dtBillData);
                localReport.DataSources.Clear();
                localReport.DataSources.Add(rds);

                // 3. Render the RDLC report to a PDF Byte Array
                string reportType = "PDF";
                string mimeType;
                string encoding;
                string fileNameExtension;
                Warning[] warnings;
                string[] streams;

                byte[] renderedBytes = localReport.Render(
                    reportType,
                    null, // Device info XML (can be left null)
                    out mimeType,
                    out encoding,
                    out fileNameExtension,
                    out streams,
                    out warnings
                );

                // 4. Send the PDF directly to the browser and trigger print
                Response.Clear();
                Response.ContentType = "application/pdf";

                // "inline" keeps it in the same window frame instead of downloading as an attachment
                Response.AddHeader("content-disposition", "inline; filename=Bill.pdf");

                // Crucial step: Tells the browser's built-in PDF player to launch the print dialog immediately
                Response.AddHeader("Content-Length", renderedBytes.Length.ToString());

                Response.BinaryWrite(renderedBytes);
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Error Message", $"alert('{ex.Message}')", true);
            }
        }

        private void PrintCustomerBill(string bill_id)
        {
            try
            {
                // 1. Fetch data
                string query = $@"select 
                                b.bill_id,
                                b.bill_name,
                                c.name, c.mobile,
                                wm.work,
                                w.total_amount, w.received_amount, w.balance_amount
                                from
                                bill b
                                join customer c on b.bill_id = c.bill_id
                                join work w on c.customer_id = w.customer_id
                                join work_master wm on w.work_master_id = wm.work_master_id
                                where b.bill_id = {bill_id}";
                DataTable dtBillData = commanCode.getDataTable(query);

                // 2. Set up the local report engine programmatically
                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/rdlc/rptWorkBill.rdlc");

                ReportDataSource rds = new ReportDataSource("dsWorkBill", dtBillData);
                localReport.DataSources.Clear();
                localReport.DataSources.Add(rds);

                // 3. Render the RDLC report to a PDF Byte Array
                string reportType = "PDF";
                string mimeType;
                string encoding;
                string fileNameExtension;
                Warning[] warnings;
                string[] streams;

                byte[] renderedBytes = localReport.Render(
                    reportType,
                    null, // Device info XML (can be left null)
                    out mimeType,
                    out encoding,
                    out fileNameExtension,
                    out streams,
                    out warnings
                );

                // 4. Send the PDF directly to the browser and trigger print
                Response.Clear();
                Response.ContentType = "application/pdf";

                // "inline" keeps it in the same window frame instead of downloading as an attachment
                Response.AddHeader("content-disposition", "inline; filename=Bill.pdf");

                // Crucial step: Tells the browser's built-in PDF player to launch the print dialog immediately
                Response.AddHeader("Content-Length", renderedBytes.Length.ToString());

                Response.BinaryWrite(renderedBytes);
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Error Message", $"alert('{ex.Message}')", true);
            }
        }


    }

}
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Xml.Resolvers;

namespace Dokaan.commanClass
{
    public class helperClass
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
                throw ex;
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
            catch(Exception ex)
            {
                throw ex;
            }
        }

        // FILL GRIDVIEW 
        public static void fillGridview(GridView gvName, string query)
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
                throw ex;
            }
        }

        // FILL DROPDOWNLIST
        public static void fillDropdown(DropDownList drpName, string query, string valueField, string textField)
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
                throw ex;
            }
        }

        // FILL DROPDOWNLIST AND SELECT ITEM BASED ON VALUE
        public static void drpfill(DropDownList drpName, string query, string valueField, string textField, string selectedValue)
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

                    drpName.SelectedValue = selectedValue;
                }
                else
                {
                    drpName.DataSource = null;
                    drpName.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
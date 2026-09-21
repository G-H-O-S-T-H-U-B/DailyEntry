using Dokaan.commanClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Dokaan.forms
{
    public partial class mst : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            commanCode.initNotification(lblPendingCount, lblProccessCount, lblQueryCount, lblRejectCount);
            //Session["submenu"] = ;
            //Session["menu"] = ;
        }

    }
}
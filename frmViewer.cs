using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace devexpress_forms
{
    public partial class frmViewer : Form
    {
        public frmViewer()
        {
            InitializeComponent();
        }

        private void frmViewer_Load(object sender, EventArgs e)
        {

        }
        public void loadDashboard(string filePath)
        {
            dashboardViewer1.LoadDashboard(filePath);


        }

        private void dashboardViewer1_ConfigureDataConnection(object sender, DevExpress.DashboardCommon.DashboardConfigureDataConnectionEventArgs e)
        {
            DevExpress.DataAccess.ConnectionParameters.MsSqlConnectionParameters cp;
            cp=e.ConnectionParameters as DevExpress.DataAccess.ConnectionParameters.MsSqlConnectionParameters;
            cp.UserName="sa";
            cp.Password="your_password";

        }
    }
}

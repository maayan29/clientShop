using clientShop.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clientShop.GUI
{
    public partial class FrmAllOrders : Form
    {
        Connect con;
        List<Orders> lstOrders;
        public FrmAllOrders()
        {
            InitializeComponent();
            con = new Connect();
          
        }

        private async void FrmAllOrders_Load(object sender, EventArgs e)
        {
            dgvAllOrders.DataSource = await con.GetAllOrders();
        }

        private async void FrmAllOrders_Load_1(object sender, EventArgs e)
        {
            lstOrders = await con.GetAllOrders();
            dgvAllOrders.DataSource = lstOrders.Select(p => new
            {
                p.OrderId,
                p.CustomerNum,
                p.OrderDate,
                p.TotalPrice,
                p.ShippingId,
                p.GiftCard,
            }).ToList();
            dgvAllOrders.Columns[0].HeaderText = "קוד הזמנה";
            dgvAllOrders.Columns[1].HeaderText = "מספר לקוח ";
            dgvAllOrders.Columns[2].HeaderText = "תאריך הזמנה";
            dgvAllOrders.Columns[3].HeaderText = "סכום של סך הכל";
            dgvAllOrders.Columns[4].HeaderText = "קוד משלוח";
            dgvAllOrders.Columns[5].HeaderText = "גיפקארד";
            dgvAllOrders.Columns[0].Width = 50;
        }

        private void dgvAllOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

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

    public partial class FrmAllShipping : Form
    {
        Connect con;
        List<Shipping> lstShipping;
        public FrmAllShipping()
        {
            InitializeComponent();
            con = new Connect();
        }

        private async void FrmAllShipping_Load(object sender, EventArgs e)
        {
            dgvAllShipping.DataSource = await con.GetAllShipping();
            dgvAllShipping.DataSource = lstShipping.Select(p => new
            {
                p.ShippingId,
                p.ShippingDate,
                p.StatusServer,
            }).ToList();
            dgvAllShipping.Columns[0].HeaderText = "מספר משלוח";
            dgvAllShipping.Columns[1].HeaderText = "תאריך המשלוח";
            dgvAllShipping.Columns[2].HeaderText = "מצב המשלוח";
            dgvAllShipping.Columns[0].Width = 50;

        }

        public void Filter()
        {
            dgvAllShipping.DataSource = lstShipping.Select(p => new
            {
                p.ShippingId,
                p.ShippingDate,
                p.StatusServer,
            }).ToList();
            dgvAllShipping.Columns[0].HeaderText = "מספר משלוח";
            dgvAllShipping.Columns[1].HeaderText = "תאריך המשלוח";
            dgvAllShipping.Columns[2].HeaderText = "מצב המשלוח";
            dgvAllShipping.Columns[0].Width = 50;

        }
    



    }
}

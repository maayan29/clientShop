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
    public partial class FrmAllCustomer : Form
    {
        Connect con;
        List<Customers> lstCustomers;
        public FrmAllCustomer()
        {
            InitializeComponent();
            con= new Connect(); 
        }

        private async void FrmAllCustomer_Load(object sender, EventArgs e)
        {
           lstCustomers =await con.GetAllCustomer();
            dgvAllCustomer.DataSource = lstCustomers.Select(p => new
            {
                p.CustomerId,
                p.CustomerNum,
                p.Firstname,
                p.Lastname,
                p.Email,
                p.Phone,
                p.Address,
                p.City,
            }).ToList();
            dgvAllCustomer.Columns[0].HeaderText = "תעודת זהות לקוח";
            dgvAllCustomer.Columns[1].HeaderText = "מספר לקוח";
            dgvAllCustomer.Columns[2].HeaderText = "שם פרטי";
            dgvAllCustomer.Columns[3].HeaderText = "שם משפחה";
            dgvAllCustomer.Columns[5].HeaderText = "דואר אלקטרוני";
            dgvAllCustomer.Columns[6].HeaderText = "כתובת";
            dgvAllCustomer.Columns[7].HeaderText = "עיר";
            dgvAllCustomer.Columns[0].Width = 50;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

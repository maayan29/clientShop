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

      public void Filter()
        {
            dgvAllCustomer.DataSource = lstCustomers.Where
            (
                 x=>x.CustomerId.IndexOf(textid.Text)==0 
                 && (x.Firstname+" "+x.Lastname).Contains(textname.Text)
                 && x.City.Contains(textcity.Text)
                 && x.Email.Contains(textmeel.Text)
            )
            .Select(p => new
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

        private void textid_TextChanged(object sender, EventArgs e)
        {
            Filter();
        }

        private void textname_TextChanged(object sender, EventArgs e)
        {
            Filter();

        }

        private void textcity_TextChanged(object sender, EventArgs e)
        {
            Filter();

        }

        private void textmeel_TextChanged(object sender, EventArgs e)
        {
            Filter();

        }

        private void btnfilter_Click(object sender, EventArgs e)
        {
            groupBox.Visible = true;
        }
    }
}

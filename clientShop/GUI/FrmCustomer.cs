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
using static System.Net.Mime.MediaTypeNames;

namespace clientShop.GUI
{
        public partial class FrmCustomer : Form
        {
            Customers c;
            public FrmCustomer()
            {
                InitializeComponent();
                c = new Customers();
            }
            //פעולה שבודקת האם כל הנתונים תקינים
            public bool Check()
            {
                errorProvider1.Clear();
                bool b = true;
                if (txtId.Text == "")
                {
                    b = false;
                    errorProvider1.SetError(txtId, "לא הקשת תעודת זהות");
                }
                else
                    if (validation.LegalId(txtId.Text) == false)
                {
                    b = false;
                    errorProvider1.SetError(txtId, " תעודת זהות שגויה");
                }
                return b;
            }
            private void btnAddCustomer_Click(object sender, EventArgs e)
            {
               
            }

        private void FrmCustomer_Load(object sender, EventArgs e)
        {

        }

        private void btnAddCustomer_Click_1(object sender, EventArgs e)
        {
            if (Check())
            {
                c.CustomerId = txtId.Text;
                c.Firstname = txtName.Text;
                //c.Lastname = txtLastName.Text;
                //c.Phone = txtPhone.Text;
                //c.Email = txtEmail.Text;
                //c.Address = txtAddress.Text;
                //c.City = txtCity.Text;
                //c.Status = true;
                //c.CustomerNum = 0;
                MessageBox.Show("הלקוח נוסף בהצלחה");
            }
        }
    }

    
}

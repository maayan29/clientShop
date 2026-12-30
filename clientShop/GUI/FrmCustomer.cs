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
            Connect con;
            List<Customers> lstCustomers;
            public FrmCustomer()
            {
                InitializeComponent();
                c = new Customers();
              con = new Connect();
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
                //בדיקת שם פרטי
                if(txtName.Text=="")
                {
                b = false;
                errorProvider1.SetError(txtName, "לא הקשת שם פרטי");
                }
                else
                if(validation.IsHebrew(txtName.Text) == false)
              {
                b = false;
                errorProvider1.SetError(txtName, "שם פרטי שגוי");
             }
            //בדיקת שם משפחה
            if (txtLastname.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtLastname, "לא הקשת שם משפחה");
            }
            else
            if (validation.IsHebrew(txtLastname.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtLastname, "שם משפחה שגוי");
            }
            //בדיקת מספר טלפון
            if (txtPhone.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtPhone, "לא הקשת טלפון");
            }
            else
            if (validation.IsCellPhone(txtPhone.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtPhone, "מספר טלפון שגוי");
            }
            //בדיקת מייל
            if (txtEmail.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtEmail, "לא הקשת מייל");
            }
            else
            if (validation.CheackMail(txtEmail.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtEmail, "מייל שגוי");
            }
            //בדיקת כתובת
            if (txtAddres.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtAddres, "לא הקשת כתובת");
            }
            else
            if (!validation.IsHebrew(txtAddres.Text) == false || !validation.IsNumber(txtAddres.Text))
            {
                b = false;
                errorProvider1.SetError(txtAddres, "כתובת שגויה");
            }
            //בדיקת עיר
            if (txtCity.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtCity, "לא הקשת עיר");
            }
            else
            if (validation.IsHebrew(txtCity.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtCity, "עיר שגויה");
            }
            return b;

        }

        private void btnAddCustomer_Click_1(object sender, EventArgs e)
        {
            if (Check())
            {
                c.CustomerId = txtId.Text;
                c.Firstname = txtName.Text;
                c.Lastname = txtLastname.Text;
                c.Phone = txtPhone.Text;
                c.Email = txtEmail.Text;
                c.Address = txtAddres.Text;
                c.City = txtCity.Text;
                c.Status = true;
                //c.CustomerNum = 0;
                MessageBox.Show("הלקוח נוסף בהצלחה");
                con.AddCustomer(c);
            }
        }
        private async void FrmCustomer_Load(object sender, EventArgs e)
        {
            
        }

        private async void FrmCustomer_Load_1(object sender, EventArgs e)
        {
lstCustomers = await con.GetAllCustomer();
            label9.Text = (lstCustomers.Max(x => x.CustomerNum) + 1).ToString();
        }
    }


}

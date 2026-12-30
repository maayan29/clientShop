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
using System.Xml.Linq;

namespace clientShop.GUI
{
    public partial class FrmGiftCards : Form
    {
        GiftCards g;
        Connect con;
        List<GiftCards> lstGiftCards;

        public FrmGiftCards()
        {
            InitializeComponent();
            g = new GiftCards();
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
            if (txtName.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtName, "לא הקשת שם פרטי");
            }
            else
            if (validation.IsHebrew(txtName.Text) == false)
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

            private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

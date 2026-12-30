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
    public partial class FrmProduct : Form
    {
        Products p;
        Connect con;
        List<Products> lstProducts;
        public FrmProduct()
        {
            InitializeComponent();
            p = new Products();
            con = new Connect();
        }
        //פעולה שבודקת האם כל הנתונים תקינים
        public bool Check()
        {
            errorProvider1.Clear();
            bool b = true;
            if (txtnameproduct.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtnameproduct, "לא הקשת שם מוצר");
            }
            else
            if (validation.IsHebrew(txtnameproduct.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtnameproduct, "שם מוצר שגויה");
            }
            //בדיקת קטגוריה
            if (txtcategory.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtcategory, "לא הקשת קטגוריה");
            }
            else
            if (validation.IsHebrew(txtcategory.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtcategory, "שם קטגוריה שגויה");
            }
            //בדיקת חומר
            if (txtmatiral.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtmatiral, "לא הקשת חומר");
            }
            else
            if (validation.IsHebrew(txtmatiral.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtmatiral, "חומר שגוי");
            }
            //בדיקת תיאור  
            if (txtDescription.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtDescription, "לא הקשת תיאור");
            }
            else
            if (validation.IsHebrew(txtDescription.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtDescription, "תיאור שגוי");
            }
            //בדיקת מחיר
            if (txtprice.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtprice, "לא הקשת מחיר");
            }
            else
            if (validation.IsNumber(txtprice.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtprice, "מחיר שגוי");
            }
            //בדיקת מלאי
            if (txtStock.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtStock, "לא הקשת מלאי");
            }
            else
            if (!validation.IsNumber(txtStock.Text))
            {
                b = false;
                errorProvider1.SetError(txtStock, "מלאי שגויה");
            }
            //בדיקת תמונה
            if (txtImage.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtImage, "לא הקשת תמונה");
            }
            else
            if (validation.IsHebrew(txtImage.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtImage, "תמונה שגויה");
            }
            //בדיקת הנחה
            if (txtDiscount.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtDiscount, "לא הקשת הנחה");
            }
            else
            if (validation.IsNumber(txtDiscount.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtDiscount, "הנחה שגויה");
            }
            //תאריך התחלת המחיר
            if (txtStartDate.Text == "")
            {
                b = false;
                errorProvider1.SetError(txtStartDate, "לא הקשת תאריך התחלת המחיר");
            }
            else
            if (validation.IsNumber(txtStartDate.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtStartDate, "תאריך התחלת המחיר שגויה");
            }
            return b;

        }
        private void btnAddproduct_Click_1(object sender, EventArgs e)
        {
          
        }

        private async void FrmProduct_Load(object sender, EventArgs e)
        {
            lstProducts = await con.GetAllProducts();
            label2.Text = (lstProducts.Max(x => x.ProductId) + 1).ToString();
        }

        private void btnAddproduct_Click(object sender, EventArgs e)
        {
  if (Check())
            {
                p.ProductName = txtnameproduct.Text;
                p.Category = txtcategory.Text;
                p.Material = txtmatiral.Text;
                p.Description = txtDescription.Text;
                //p.Price = txtprice.Text;
                //p.Stock = txtStock.Text;
                p.Image= txtImage.Text;
                //p.Discount = txtDiscount.Text;
                p.StartDate = txtStartDate.Text;
                p.Status = true;
                con.Addproduct(p);
               
            }
        }
    }

}


  
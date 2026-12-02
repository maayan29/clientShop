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
    public partial class fmrAllOederDetail : Form
    {
        Connect con;
        List<OederDetail> lstOederDetail;
        public fmrAllOederDetail()
        {
            InitializeComponent();
            con = new Connect();
        }

        private async void fmrAllOederDetail_Load(object sender, EventArgs e)
        {
            lstOederDetail = await con.GetAllOederDetail();
            dgvAllOederDetail.DataSource = lstOederDetail.Select(p => new
            {
                p.CodeOrder,
                p.CodeProdect,
                p.PriceAddition,
                p.DiscibeAddition,
            }).ToList();
            dgvAllOederDetail.Columns[0].HeaderText = "קוד ההזמנה";
            dgvAllOederDetail.Columns[1].HeaderText = " קוד המוצר";
            dgvAllOederDetail.Columns[2].HeaderText = "תוספת מחיר";
            dgvAllOederDetail.Columns[3].HeaderText = "תיאור תוספת";
            dgvAllOederDetail.Columns[0].Width = 50;
        }
    }
}

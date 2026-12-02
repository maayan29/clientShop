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
    public partial class FrmAllGiftCards : Form
    {
            Connect con;
            public FrmAllGiftCards()
            {
                InitializeComponent();
                con = new Connect();
            }
        List<GiftCards> lstGiftCards;
        private async void FrmAllGiftCards_Load(object sender, EventArgs e)
            {
            }

        private async void FrmAllGiftCards_Load_1(object sender, EventArgs e)
        {
            dgvAllGiftCards.DataSource = await con.GetAllGiftCards();
            dgvAllGiftCards.DataSource = lstGiftCards.Select(p => new
            {
                p.GiftCardId,
                p.IsUsed,
                p.ExpirationDate,
                p.Amount,
            }).ToList();
            dgvAllGiftCards.Columns[0].HeaderText = "מספר הגיפקארד";
            dgvAllGiftCards.Columns[1].HeaderText = "האם הוא משומש";
            dgvAllGiftCards.Columns[2].HeaderText = "תאריך תפוגה";
            dgvAllGiftCards.Columns[0].Width = 50;


        }
    }
    }


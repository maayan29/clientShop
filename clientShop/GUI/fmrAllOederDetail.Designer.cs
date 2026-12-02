namespace clientShop.GUI
{
    partial class fmrAllOederDetail
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvAllOederDetail = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllOederDetail)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAllOederDetail
            // 
            this.dgvAllOederDetail.AccessibleName = "";
            this.dgvAllOederDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllOederDetail.Location = new System.Drawing.Point(147, 42);
            this.dgvAllOederDetail.Name = "dgvAllOederDetail";
            this.dgvAllOederDetail.Size = new System.Drawing.Size(485, 306);
            this.dgvAllOederDetail.TabIndex = 0;
            //this.dgvAllOederDetail.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // fmrAllOederDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvAllOederDetail);
            this.Name = "fmrAllOederDetail";
            this.Text = "fmrAllOederDetail";
            this.Load += new System.EventHandler(this.fmrAllOederDetail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllOederDetail)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAllOederDetail;
    }
}
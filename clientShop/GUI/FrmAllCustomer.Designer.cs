namespace clientShop.GUI
{
    partial class FrmAllCustomer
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
            this.dgvAllCustomer = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnfilter = new System.Windows.Forms.Button();
            this.סינון = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textid = new System.Windows.Forms.TextBox();
            this.textmeel = new System.Windows.Forms.TextBox();
            this.textcity = new System.Windows.Forms.TextBox();
            this.textname = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllCustomer)).BeginInit();
            this.סינון.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAllCustomer
            // 
            this.dgvAllCustomer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllCustomer.Location = new System.Drawing.Point(45, 108);
            this.dgvAllCustomer.Name = "dgvAllCustomer";
            this.dgvAllCustomer.Size = new System.Drawing.Size(514, 302);
            this.dgvAllCustomer.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label1.Location = new System.Drawing.Point(229, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 31);
            this.label1.TabIndex = 2;
            this.label1.Text = "טבלת לקוחות";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnfilter
            // 
            this.btnfilter.Location = new System.Drawing.Point(785, 33);
            this.btnfilter.Name = "btnfilter";
            this.btnfilter.Size = new System.Drawing.Size(197, 25);
            this.btnfilter.TabIndex = 3;
            this.btnfilter.Text = "פתח סינון";
            this.btnfilter.UseVisualStyleBackColor = true;
            // 
            // סינון
            // 
            this.סינון.Controls.Add(this.textname);
            this.סינון.Controls.Add(this.textcity);
            this.סינון.Controls.Add(this.textmeel);
            this.סינון.Controls.Add(this.textid);
            this.סינון.Controls.Add(this.label5);
            this.סינון.Controls.Add(this.label4);
            this.סינון.Controls.Add(this.label3);
            this.סינון.Controls.Add(this.label2);
            this.סינון.Location = new System.Drawing.Point(678, 108);
            this.סינון.Name = "סינון";
            this.סינון.Size = new System.Drawing.Size(307, 254);
            this.סינון.TabIndex = 4;
            this.סינון.TabStop = false;
            this.סינון.Text = "סינון";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(217, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "סנן לפי ת.ז";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(217, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "סנן לפי מייל";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(217, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "סנן לפי עיר";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(217, 63);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "סנן לפי שם";
            // 
            // textid
            // 
            this.textid.Location = new System.Drawing.Point(94, 34);
            this.textid.Name = "textid";
            this.textid.Size = new System.Drawing.Size(100, 20);
            this.textid.TabIndex = 4;
            // 
            // textmeel
            // 
            this.textmeel.Location = new System.Drawing.Point(94, 117);
            this.textmeel.Name = "textmeel";
            this.textmeel.Size = new System.Drawing.Size(100, 20);
            this.textmeel.TabIndex = 5;
            // 
            // textcity
            // 
            this.textcity.Location = new System.Drawing.Point(94, 91);
            this.textcity.Name = "textcity";
            this.textcity.Size = new System.Drawing.Size(100, 20);
            this.textcity.TabIndex = 6;
            // 
            // textname
            // 
            this.textname.Location = new System.Drawing.Point(94, 63);
            this.textname.Name = "textname";
            this.textname.Size = new System.Drawing.Size(100, 20);
            this.textname.TabIndex = 7;
            // 
            // FrmAllCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1144, 450);
            this.Controls.Add(this.סינון);
            this.Controls.Add(this.btnfilter);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvAllCustomer);
            this.Name = "FrmAllCustomer";
            this.Text = "הצגה של כל הלקוחות";
            this.Load += new System.EventHandler(this.FrmAllCustomer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllCustomer)).EndInit();
            this.סינון.ResumeLayout(false);
            this.סינון.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAllCustomer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnfilter;
        private System.Windows.Forms.GroupBox סינון;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textname;
        private System.Windows.Forms.TextBox textcity;
        private System.Windows.Forms.TextBox textmeel;
        private System.Windows.Forms.TextBox textid;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
    }
}
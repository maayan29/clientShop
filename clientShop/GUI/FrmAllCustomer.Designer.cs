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
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.textname = new System.Windows.Forms.TextBox();
            this.textcity = new System.Windows.Forms.TextBox();
            this.textmeel = new System.Windows.Forms.TextBox();
            this.textid = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllCustomer)).BeginInit();
            this.groupBox.SuspendLayout();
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
            // 
            // btnfilter
            // 
            this.btnfilter.Location = new System.Drawing.Point(722, 61);
            this.btnfilter.Name = "btnfilter";
            this.btnfilter.Size = new System.Drawing.Size(197, 25);
            this.btnfilter.TabIndex = 3;
            this.btnfilter.Text = "פתח סינון";
            this.btnfilter.UseVisualStyleBackColor = true;
            this.btnfilter.Click += new System.EventHandler(this.btnfilter_Click);
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.textname);
            this.groupBox.Controls.Add(this.textcity);
            this.groupBox.Controls.Add(this.textmeel);
            this.groupBox.Controls.Add(this.textid);
            this.groupBox.Controls.Add(this.label5);
            this.groupBox.Controls.Add(this.label4);
            this.groupBox.Controls.Add(this.label3);
            this.groupBox.Controls.Add(this.label2);
            this.groupBox.Location = new System.Drawing.Point(680, 108);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(302, 178);
            this.groupBox.TabIndex = 4;
            this.groupBox.TabStop = false;
            this.groupBox.Text = "סינון";
            this.groupBox.Visible = false;
            // 
            // textname
            // 
            this.textname.Location = new System.Drawing.Point(94, 63);
            this.textname.Name = "textname";
            this.textname.Size = new System.Drawing.Size(100, 20);
            this.textname.TabIndex = 7;
            this.textname.TextChanged += new System.EventHandler(this.textname_TextChanged);
            // 
            // textcity
            // 
            this.textcity.Location = new System.Drawing.Point(94, 91);
            this.textcity.Name = "textcity";
            this.textcity.Size = new System.Drawing.Size(100, 20);
            this.textcity.TabIndex = 6;
            this.textcity.TextChanged += new System.EventHandler(this.textcity_TextChanged);
            // 
            // textmeel
            // 
            this.textmeel.Location = new System.Drawing.Point(94, 117);
            this.textmeel.Name = "textmeel";
            this.textmeel.Size = new System.Drawing.Size(100, 20);
            this.textmeel.TabIndex = 5;
            this.textmeel.TextChanged += new System.EventHandler(this.textmeel_TextChanged);
            // 
            // textid
            // 
            this.textid.Location = new System.Drawing.Point(94, 34);
            this.textid.Name = "textid";
            this.textid.Size = new System.Drawing.Size(100, 20);
            this.textid.TabIndex = 4;
            this.textid.TextChanged += new System.EventHandler(this.textid_TextChanged);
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
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(217, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "סנן לפי עיר";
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(217, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "סנן לפי ת.ז";
            // 
            // FrmAllCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1144, 450);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.btnfilter);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvAllCustomer);
            this.Name = "FrmAllCustomer";
            this.Text = "הצגה של כל הלקוחות";
            this.Load += new System.EventHandler(this.FrmAllCustomer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllCustomer)).EndInit();
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAllCustomer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnfilter;
        private System.Windows.Forms.GroupBox groupBox;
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
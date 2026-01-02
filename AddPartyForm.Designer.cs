namespace Cheque_Tracker
{
    partial class AddPartyForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddPartyForm));
            this.Bank_Search = new System.Windows.Forms.TextBox();
            this.State_Fill = new System.Windows.Forms.TextBox();
            this.Address = new System.Windows.Forms.TextBox();
            this.District_Fill = new System.Windows.Forms.TextBox();
            this.Party_Name_Fill = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.PartydataGridView = new System.Windows.Forms.DataGridView();
            this.button3 = new System.Windows.Forms.Button();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PartydataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // Bank_Search
            // 
            this.Bank_Search.Location = new System.Drawing.Point(548, 7);
            this.Bank_Search.Name = "Bank_Search";
            this.Bank_Search.Size = new System.Drawing.Size(279, 26);
            this.Bank_Search.TabIndex = 24;
            // 
            // State_Fill
            // 
            this.State_Fill.Location = new System.Drawing.Point(339, 67);
            this.State_Fill.Name = "State_Fill";
            this.State_Fill.Size = new System.Drawing.Size(141, 26);
            this.State_Fill.TabIndex = 22;
            // 
            // Address
            // 
            this.Address.Location = new System.Drawing.Point(114, 36);
            this.Address.Name = "Address";
            this.Address.Size = new System.Drawing.Size(366, 26);
            this.Address.TabIndex = 20;
            // 
            // District_Fill
            // 
            this.District_Fill.Location = new System.Drawing.Point(114, 68);
            this.District_Fill.Name = "District_Fill";
            this.District_Fill.Size = new System.Drawing.Size(158, 26);
            this.District_Fill.TabIndex = 21;
            // 
            // Party_Name_Fill
            // 
            this.Party_Name_Fill.Location = new System.Drawing.Point(114, 4);
            this.Party_Name_Fill.Name = "Party_Name_Fill";
            this.Party_Name_Fill.Size = new System.Drawing.Size(366, 26);
            this.Party_Name_Fill.TabIndex = 19;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(491, 10);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 20);
            this.label4.TabIndex = 16;
            this.label4.Text = "Bank";
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Location = new System.Drawing.Point(9, 41);
            this.Label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(75, 20);
            this.Label5.TabIndex = 14;
            this.Label5.Text = "Address";
            this.Label5.Click += new System.EventHandler(this.Label5_Click);
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Location = new System.Drawing.Point(279, 71);
            this.Label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(53, 20);
            this.Label3.TabIndex = 13;
            this.Label3.Text = "State";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(9, 73);
            this.Label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(66, 20);
            this.Label2.TabIndex = 17;
            this.Label2.Text = "District";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(11, 7);
            this.Label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(101, 20);
            this.Label1.TabIndex = 11;
            this.Label1.Text = "Party Name";
            this.Label1.Click += new System.EventHandler(this.Label1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.button11);
            this.panel1.Controls.Add(this.SaveBtn);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.Address);
            this.panel1.Controls.Add(this.Label1);
            this.panel1.Controls.Add(this.Label5);
            this.panel1.Controls.Add(this.Party_Name_Fill);
            this.panel1.Controls.Add(this.Bank_Search);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.District_Fill);
            this.panel1.Controls.Add(this.Label2);
            this.panel1.Controls.Add(this.State_Fill);
            this.panel1.Controls.Add(this.Label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1054, 125);
            this.panel1.TabIndex = 28;
            // 
            // PartydataGridView
            // 
            this.PartydataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.PartydataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.PartydataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PartydataGridView.Location = new System.Drawing.Point(0, 125);
            this.PartydataGridView.Name = "PartydataGridView";
            this.PartydataGridView.Size = new System.Drawing.Size(1054, 484);
            this.PartydataGridView.TabIndex = 29;
            this.PartydataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.PartydataGridView_CellContentClick);
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.Location = new System.Drawing.Point(982, 4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(60, 54);
            this.button3.TabIndex = 25;
            this.button3.UseVisualStyleBackColor = false;
            // 
            // SaveBtn
            // 
            this.SaveBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SaveBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.SaveBtn.Image = ((System.Drawing.Image)(resources.GetObject("SaveBtn.Image")));
            this.SaveBtn.Location = new System.Drawing.Point(916, 3);
            this.SaveBtn.Name = "SaveBtn";
            this.SaveBtn.Size = new System.Drawing.Size(60, 54);
            this.SaveBtn.TabIndex = 25;
            this.SaveBtn.UseVisualStyleBackColor = false;
            // 
            // button11
            // 
            this.button11.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button11.Image = ((System.Drawing.Image)(resources.GetObject("button11.Image")));
            this.button11.Location = new System.Drawing.Point(982, 64);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(60, 54);
            this.button11.TabIndex = 26;
            this.button11.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(916, 63);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(60, 54);
            this.button1.TabIndex = 26;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // AddPartyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1054, 609);
            this.Controls.Add(this.PartydataGridView);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "AddPartyForm";
            this.Text = "AddPartyForm";
            this.Load += new System.EventHandler(this.AddPartyForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PartydataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox Bank_Search;
        private System.Windows.Forms.TextBox State_Fill;
        private System.Windows.Forms.TextBox Address;
        private System.Windows.Forms.TextBox District_Fill;
        private System.Windows.Forms.TextBox Party_Name_Fill;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label Label5;
        private System.Windows.Forms.Label Label3;
        private System.Windows.Forms.Label Label2;
        private System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView PartydataGridView;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button1;
    }
}
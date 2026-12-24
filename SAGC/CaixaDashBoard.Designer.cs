namespace SAGC
{
    partial class CaixaDashBoard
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
            this.PanelBtn = new System.Windows.Forms.Panel();
            this.BtnLogout = new System.Windows.Forms.Button();
            this.BtnProducts = new System.Windows.Forms.Button();
            this.BtnOverView = new System.Windows.Forms.Button();
            this.BtnSale = new System.Windows.Forms.Button();
            this.LbDisplayname = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.PanelContainer = new System.Windows.Forms.Panel();
            this.PanelBtn.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelBtn
            // 
            this.PanelBtn.BackColor = System.Drawing.SystemColors.Control;
            this.PanelBtn.Controls.Add(this.BtnProducts);
            this.PanelBtn.Controls.Add(this.BtnLogout);
            this.PanelBtn.Controls.Add(this.BtnOverView);
            this.PanelBtn.Controls.Add(this.BtnSale);
            this.PanelBtn.Location = new System.Drawing.Point(0, 0);
            this.PanelBtn.Margin = new System.Windows.Forms.Padding(4);
            this.PanelBtn.Name = "PanelBtn";
            this.PanelBtn.Size = new System.Drawing.Size(267, 841);
            this.PanelBtn.TabIndex = 0;
            // 
            // BtnLogout
            // 
            this.BtnLogout.BackColor = System.Drawing.Color.Brown;
            this.BtnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLogout.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnLogout.ForeColor = System.Drawing.Color.White;
            this.BtnLogout.Location = new System.Drawing.Point(16, 743);
            this.BtnLogout.Margin = new System.Windows.Forms.Padding(4);
            this.BtnLogout.Name = "BtnLogout";
            this.BtnLogout.Size = new System.Drawing.Size(233, 62);
            this.BtnLogout.TabIndex = 5;
            this.BtnLogout.Text = "Encerrar sessao";
            this.BtnLogout.UseVisualStyleBackColor = false;
            this.BtnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            // 
            // BtnProducts
            // 
            this.BtnProducts.BackColor = System.Drawing.Color.WhiteSmoke;
            this.BtnProducts.FlatAppearance.BorderSize = 0;
            this.BtnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnProducts.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(50)))));
            this.BtnProducts.Location = new System.Drawing.Point(16, 239);
            this.BtnProducts.Margin = new System.Windows.Forms.Padding(4);
            this.BtnProducts.Name = "BtnProducts";
            this.BtnProducts.Size = new System.Drawing.Size(233, 62);
            this.BtnProducts.TabIndex = 5;
            this.BtnProducts.Text = "Produtos";
            this.BtnProducts.UseVisualStyleBackColor = false;
            this.BtnProducts.Click += new System.EventHandler(this.NavBar_Click);
            // 
            // BtnOverView
            // 
            this.BtnOverView.BackColor = System.Drawing.Color.Black;
            this.BtnOverView.FlatAppearance.BorderColor = System.Drawing.SystemColors.AppWorkspace;
            this.BtnOverView.FlatAppearance.BorderSize = 0;
            this.BtnOverView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnOverView.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnOverView.ForeColor = System.Drawing.Color.White;
            this.BtnOverView.Location = new System.Drawing.Point(16, 96);
            this.BtnOverView.Margin = new System.Windows.Forms.Padding(4);
            this.BtnOverView.Name = "BtnOverView";
            this.BtnOverView.Size = new System.Drawing.Size(233, 62);
            this.BtnOverView.TabIndex = 5;
            this.BtnOverView.Text = "Visao Geral";
            this.BtnOverView.UseVisualStyleBackColor = false;
            this.BtnOverView.Click += new System.EventHandler(this.NavBar_Click);
            // 
            // BtnSale
            // 
            this.BtnSale.BackColor = System.Drawing.Color.WhiteSmoke;
            this.BtnSale.FlatAppearance.BorderColor = System.Drawing.Color.AliceBlue;
            this.BtnSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSale.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(50)))));
            this.BtnSale.Location = new System.Drawing.Point(16, 169);
            this.BtnSale.Margin = new System.Windows.Forms.Padding(4);
            this.BtnSale.Name = "BtnSale";
            this.BtnSale.Size = new System.Drawing.Size(233, 62);
            this.BtnSale.TabIndex = 5;
            this.BtnSale.Text = "Faturar";
            this.BtnSale.UseVisualStyleBackColor = false;
            this.BtnSale.Click += new System.EventHandler(this.NavBar_Click);
            // 
            // LbDisplayname
            // 
            this.LbDisplayname.AutoSize = true;
            this.LbDisplayname.Font = new System.Drawing.Font("Arial", 10.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbDisplayname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(50)))));
            this.LbDisplayname.Location = new System.Drawing.Point(1095, 24);
            this.LbDisplayname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LbDisplayname.Name = "LbDisplayname";
            this.LbDisplayname.Size = new System.Drawing.Size(124, 21);
            this.LbDisplayname.TabIndex = 4;
            this.LbDisplayname.Text = "carregando...";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panel2.Controls.Add(this.pictureBox3);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.LbDisplayname);
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1344, 63);
            this.panel2.TabIndex = 6;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::SAGC.Properties.Resources.Logótipo_SAGC_para_Gestão_de_Caixa;
            this.pictureBox3.Location = new System.Drawing.Point(16, 3);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(75, 57);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 7;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::SAGC.Properties.Resources.user;
            this.pictureBox1.Location = new System.Drawing.Point(1062, 18);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(36, 31);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // PanelContainer
            // 
            this.PanelContainer.Location = new System.Drawing.Point(257, 62);
            this.PanelContainer.Margin = new System.Windows.Forms.Padding(4);
            this.PanelContainer.Name = "PanelContainer";
            this.PanelContainer.Size = new System.Drawing.Size(1087, 781);
            this.PanelContainer.TabIndex = 7;
            // 
            // CaixaDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1344, 838);
            this.Controls.Add(this.PanelContainer);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.PanelBtn);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CaixaDashBoard";
            this.Text = "CaixaDashBoard";
            this.Load += new System.EventHandler(this.CaixaDashBoard_Load);
            this.PanelBtn.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PanelBtn;
        private System.Windows.Forms.Button BtnSale;
        private System.Windows.Forms.Label LbDisplayname;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button BtnLogout;
        private System.Windows.Forms.Button BtnProducts;
        private System.Windows.Forms.Button BtnOverView;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Panel PanelContainer;
    }
}
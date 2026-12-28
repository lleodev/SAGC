namespace SAGC
{
    partial class SaleControl
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.ProductList = new System.Windows.Forms.ListView();
            this.productID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.productName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.productPrice = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.productweight = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.productQuant = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel1 = new System.Windows.Forms.Panel();
            this.Lbtotal = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.BtnDone = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ProductList
            // 
            this.ProductList.BackColor = System.Drawing.SystemColors.Control;
            this.ProductList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ProductList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.productID,
            this.productName,
            this.productPrice,
            this.productweight,
            this.productQuant});
            this.ProductList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductList.HideSelection = false;
            this.ProductList.Location = new System.Drawing.Point(0, 0);
            this.ProductList.Margin = new System.Windows.Forms.Padding(4);
            this.ProductList.Name = "ProductList";
            this.ProductList.Size = new System.Drawing.Size(1087, 495);
            this.ProductList.TabIndex = 1;
            this.ProductList.UseCompatibleStateImageBehavior = false;
            this.ProductList.View = System.Windows.Forms.View.Details;
            this.ProductList.SelectedIndexChanged += new System.EventHandler(this.ProductList_SelectedIndexChanged);
            // 
            // productID
            // 
            this.productID.Text = "ID";
            this.productID.Width = 200;
            // 
            // productName
            // 
            this.productName.Text = "Nome";
            this.productName.Width = 204;
            // 
            // productPrice
            // 
            this.productPrice.Text = "Preco";
            this.productPrice.Width = 150;
            // 
            // productweight
            // 
            this.productweight.DisplayIndex = 4;
            this.productweight.Text = "Peso";
            this.productweight.Width = 130;
            // 
            // productQuant
            // 
            this.productQuant.DisplayIndex = 3;
            this.productQuant.Text = "Quantidade";
            this.productQuant.Width = 129;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panel1.Controls.Add(this.Lbtotal);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.BtnDone);
            this.panel1.Location = new System.Drawing.Point(0, 497);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1087, 262);
            this.panel1.TabIndex = 2;
            // 
            // Lbtotal
            // 
            this.Lbtotal.AutoSize = true;
            this.Lbtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 18.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbtotal.Location = new System.Drawing.Point(4, 22);
            this.Lbtotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Lbtotal.Name = "Lbtotal";
            this.Lbtotal.Size = new System.Drawing.Size(186, 35);
            this.Lbtotal.TabIndex = 1;
            this.Lbtotal.Text = "Total: 21000";
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Maroon;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.SystemColors.Control;
            this.button3.Location = new System.Drawing.Point(195, 159);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(177, 65);
            this.button3.TabIndex = 0;
            this.button3.Text = "Cancelar";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.Highlight;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.Control;
            this.button2.Location = new System.Drawing.Point(10, 159);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(177, 65);
            this.button2.TabIndex = 0;
            this.button2.Text = "Adicionar";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // BtnDone
            // 
            this.BtnDone.BackColor = System.Drawing.Color.Green;
            this.BtnDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDone.ForeColor = System.Drawing.SystemColors.Control;
            this.BtnDone.Location = new System.Drawing.Point(889, 159);
            this.BtnDone.Margin = new System.Windows.Forms.Padding(4);
            this.BtnDone.Name = "BtnDone";
            this.BtnDone.Size = new System.Drawing.Size(177, 65);
            this.BtnDone.TabIndex = 0;
            this.BtnDone.Text = "Concluir";
            this.BtnDone.UseVisualStyleBackColor = false;
            this.BtnDone.Click += new System.EventHandler(this.BtnDone_Click);
            // 
            // SaleControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ProductList);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "SaleControl";
            this.Size = new System.Drawing.Size(1087, 759);
            this.Load += new System.EventHandler(this.SaleControl_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView ProductList;
        private System.Windows.Forms.ColumnHeader productID;
        private System.Windows.Forms.ColumnHeader productName;
        private System.Windows.Forms.ColumnHeader productPrice;
        private System.Windows.Forms.ColumnHeader productQuant;
        private System.Windows.Forms.ColumnHeader productweight;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtnDone;
        private System.Windows.Forms.Label Lbtotal;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
    }
}

namespace SAGC
{
    partial class ProductsControl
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
            this.productStock = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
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
            this.productStock});
            this.ProductList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProductList.HideSelection = false;
            this.ProductList.Location = new System.Drawing.Point(0, 0);
            this.ProductList.Name = "ProductList";
            this.ProductList.Size = new System.Drawing.Size(815, 617);
            this.ProductList.TabIndex = 0;
            this.ProductList.UseCompatibleStateImageBehavior = false;
            this.ProductList.View = System.Windows.Forms.View.Details;
            // 
            // productID
            // 
            this.productID.Text = "ID";
            this.productID.Width = 200;
            // 
            // productName
            // 
            this.productName.Text = "Nome";
            this.productName.Width = 300;
            // 
            // productPrice
            // 
            this.productPrice.Text = "Preco";
            this.productPrice.Width = 150;
            // 
            // productStock
            // 
            this.productStock.Text = "Stock";
            this.productStock.Width = 150;
            // 
            // ProductsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ProductList);
            this.Name = "ProductsControl";
            this.Size = new System.Drawing.Size(815, 617);
            this.Load += new System.EventHandler(this.ProductsControl_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView ProductList;
        private System.Windows.Forms.ColumnHeader productID;
        private System.Windows.Forms.ColumnHeader productName;
        private System.Windows.Forms.ColumnHeader productPrice;
        private System.Windows.Forms.ColumnHeader productStock;
    }
}

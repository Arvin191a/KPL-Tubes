namespace View
{
    partial class Homepage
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
            labelHomepage = new Label();
            buttonAdd = new Button();
            buttonSearch = new Button();
            buttonDelete = new Button();
            lihatTabel = new Button();
            SuspendLayout();
            // 
            // labelHomepage
            // 
            labelHomepage.AutoSize = true;
            labelHomepage.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelHomepage.Location = new Point(27, 16);
            labelHomepage.Name = "labelHomepage";
            labelHomepage.Size = new Size(302, 41);
            labelHomepage.TabIndex = 0;
            labelHomepage.Text = "Homepage Gudang";
            labelHomepage.Click += labelHomepage_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(27, 74);
            buttonAdd.Margin = new Padding(3, 2, 3, 2);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(125, 43);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Add Barang";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(27, 139);
            buttonSearch.Margin = new Padding(3, 2, 3, 2);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(125, 43);
            buttonSearch.TabIndex = 3;
            buttonSearch.Text = "Search Barang";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(248, 139);
            buttonDelete.Margin = new Padding(3, 2, 3, 2);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(125, 43);
            buttonDelete.TabIndex = 4;
            buttonDelete.Text = "Delete Barang";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // lihatTabel
            // 
            lihatTabel.Location = new Point(248, 74);
            lihatTabel.Margin = new Padding(3, 2, 3, 2);
            lihatTabel.Name = "lihatTabel";
            lihatTabel.Size = new Size(125, 43);
            lihatTabel.TabIndex = 5;
            lihatTabel.Text = "Lihat Tabel Barang";
            lihatTabel.UseVisualStyleBackColor = true;
            lihatTabel.Click += lihatTabel_Click;
            // 
            // Homepage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(428, 389);
            Controls.Add(lihatTabel);
            Controls.Add(buttonDelete);
            Controls.Add(buttonSearch);
            Controls.Add(buttonAdd);
            Controls.Add(labelHomepage);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Homepage";
            Text = "Homepage";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHomepage;
        private Button buttonAdd;
        private Button buttonSearch;
        private Button buttonDelete;
        private Button lihatTabel;
    }
}
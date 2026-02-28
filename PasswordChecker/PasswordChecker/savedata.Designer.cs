namespace PasswordChecker
{
    partial class savedata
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
            dgview = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgview).BeginInit();
            SuspendLayout();
            // 
            // dgview
            // 
            dgview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgview.Location = new Point(35, 53);
            dgview.Name = "dgview";
            dgview.RowHeadersWidth = 62;
            dgview.Size = new Size(701, 317);
            dgview.TabIndex = 0;
            // 
            // savedata
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgview);
            Name = "savedata";
            Text = "savedata";
            Load += savedata_Load;
            ((System.ComponentModel.ISupportInitialize)dgview).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgview;
    }
}
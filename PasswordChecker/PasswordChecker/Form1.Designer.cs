namespace PasswordChecker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtPassword = new TextBox();
            pbStrength = new ProgressBar();
            lblStatus = new Label();
            chkShow = new CheckBox();
            btnsuggest = new Button();
            label1 = new Label();
            label2 = new Label();
            Passwordsecuirtysystem = new Label();
            btnshowsavepas = new Button();
            btnexit = new Button();
            btnsavetohistory = new Button();
            SuspendLayout();
            // 
            // txtPassword
            // 
            txtPassword.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(331, 139);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(199, 39);
            txtPassword.TabIndex = 0;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // pbStrength
            // 
            pbStrength.Location = new Point(138, 214);
            pbStrength.Name = "pbStrength";
            pbStrength.Size = new Size(570, 34);
            pbStrength.Style = ProgressBarStyle.Continuous;
            pbStrength.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.Location = new Point(331, 271);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(142, 25);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Strength: None";
            // 
            // chkShow
            // 
            chkShow.AutoSize = true;
            chkShow.Location = new Point(543, 146);
            chkShow.Name = "chkShow";
            chkShow.Size = new Size(126, 29);
            chkShow.TabIndex = 4;
            chkShow.Text = "Show/Hide";
            chkShow.UseVisualStyleBackColor = true;
            chkShow.CheckedChanged += chkShow_CheckedChanged;
            // 
            // btnsuggest
            // 
            btnsuggest.BackColor = Color.Maroon;
            btnsuggest.ForeColor = Color.White;
            btnsuggest.Location = new Point(86, 321);
            btnsuggest.Name = "btnsuggest";
            btnsuggest.Size = new Size(237, 34);
            btnsuggest.TabIndex = 5;
            btnsuggest.Text = "Suggest Strong Password";
            btnsuggest.UseVisualStyleBackColor = false;
            btnsuggest.Click += btnsuggest_Click;
            // 
            // label1
            // 
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(331, 317);
            label1.Name = "label1";
            label1.Size = new Size(256, 38);
            label1.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Maroon;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(201, 141);
            label2.Name = "label2";
            label2.Size = new Size(122, 32);
            label2.TabIndex = 7;
            label2.Text = "Password";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // Passwordsecuirtysystem
            // 
            Passwordsecuirtysystem.BackColor = Color.Maroon;
            Passwordsecuirtysystem.Font = new Font("Monotype Corsiva", 20F, FontStyle.Bold);
            Passwordsecuirtysystem.ForeColor = Color.White;
            Passwordsecuirtysystem.Location = new Point(187, 42);
            Passwordsecuirtysystem.Name = "Passwordsecuirtysystem";
            Passwordsecuirtysystem.Size = new Size(424, 59);
            Passwordsecuirtysystem.TabIndex = 8;
            Passwordsecuirtysystem.Text = "Password Secuirty System";
            // 
            // btnshowsavepas
            // 
            btnshowsavepas.BackColor = Color.Maroon;
            btnshowsavepas.ForeColor = Color.White;
            btnshowsavepas.Location = new Point(331, 386);
            btnshowsavepas.Name = "btnshowsavepas";
            btnshowsavepas.Size = new Size(224, 34);
            btnshowsavepas.TabIndex = 10;
            btnshowsavepas.Text = "Show Save Password";
            btnshowsavepas.UseVisualStyleBackColor = false;
            btnshowsavepas.Click += btnshowsavepas_Click_1;
            // 
            // btnexit
            // 
            btnexit.BackColor = Color.Red;
            btnexit.Font = new Font("Segoe UI", 10F);
            btnexit.ForeColor = Color.White;
            btnexit.Location = new Point(662, 376);
            btnexit.Name = "btnexit";
            btnexit.Size = new Size(114, 52);
            btnexit.TabIndex = 11;
            btnexit.Text = "Exit";
            btnexit.UseVisualStyleBackColor = false;
            btnexit.Click += btnexit_Click;
            // 
            // btnsavetohistory
            // 
            btnsavetohistory.BackColor = Color.Maroon;
            btnsavetohistory.ForeColor = Color.White;
            btnsavetohistory.Location = new Point(98, 386);
            btnsavetohistory.Name = "btnsavetohistory";
            btnsavetohistory.Size = new Size(164, 34);
            btnsavetohistory.TabIndex = 9;
            btnsavetohistory.Text = "Save Password";
            btnsavetohistory.UseVisualStyleBackColor = false;
            btnsavetohistory.Click += btnsavetohistory_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(800, 450);
            Controls.Add(btnexit);
            Controls.Add(btnshowsavepas);
            Controls.Add(btnsavetohistory);
            Controls.Add(Passwordsecuirtysystem);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnsuggest);
            Controls.Add(chkShow);
            Controls.Add(lblStatus);
            Controls.Add(pbStrength);
            Controls.Add(txtPassword);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPassword;
        private ProgressBar pbStrength;
        private Label lblStatus;
        private CheckBox chkShow;
        private Button btnsuggest;
        private Label label1;
        private Label label2;
        private Label Passwordsecuirtysystem;
        private Button btnshowsavepas;
        private Button btnexit;
        private Button btnsavetohistory;
    }
}

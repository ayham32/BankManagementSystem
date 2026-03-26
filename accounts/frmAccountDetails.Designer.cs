namespace BankManagementSystem.accounts
{
    partial class frmAccountDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAccountDetails));
            this.ctrAccountInfo1 = new BankManagementSystem.accounts.Controls.ctrAccountInfo();
            this.btnClose = new System.Windows.Forms.Button();
            this.lalTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ctrAccountInfo1
            // 
            this.ctrAccountInfo1.BackColor = System.Drawing.Color.White;
            this.ctrAccountInfo1.Location = new System.Drawing.Point(-6, 57);
            this.ctrAccountInfo1.Name = "ctrAccountInfo1";
            this.ctrAccountInfo1.Size = new System.Drawing.Size(650, 556);
            this.ctrAccountInfo1.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(527, 607);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(93, 32);
            this.btnClose.TabIndex = 47;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lalTitle
            // 
            this.lalTitle.AutoSize = true;
            this.lalTitle.Font = new System.Drawing.Font("Traditional Arabic", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalTitle.ForeColor = System.Drawing.Color.Red;
            this.lalTitle.Location = new System.Drawing.Point(182, 9);
            this.lalTitle.Name = "lalTitle";
            this.lalTitle.Size = new System.Drawing.Size(271, 54);
            this.lalTitle.TabIndex = 46;
            this.lalTitle.Text = "Account Detalis";
            // 
            // frmAccountDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(632, 641);
            this.Controls.Add(this.lalTitle);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrAccountInfo1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAccountDetails";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Account Details";
            this.Load += new System.EventHandler(this.frmAccountDetails_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.ctrAccountInfo ctrAccountInfo1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lalTitle;
    }
}
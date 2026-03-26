namespace BankManagementSystem.transaction
{
    partial class frmTransaction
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTransaction));
            this.lalTitle = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.gbTrsnsaction = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.llAccountInfo = new System.Windows.Forms.LinkLabel();
            this.txtToAccount = new System.Windows.Forms.TextBox();
            this.lalToAccount = new System.Windows.Forms.Label();
            this.lalTransactionDate = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lalTransactionID = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ctrAccountInfoWithFilter1 = new BankManagementSystem.accounts.Controls.ctrAccountInfoWithFilter();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.gbTrsnsaction.SuspendLayout();
            this.SuspendLayout();
            // 
            // lalTitle
            // 
            this.lalTitle.AutoSize = true;
            this.lalTitle.BackColor = System.Drawing.Color.Black;
            this.lalTitle.Font = new System.Drawing.Font("Traditional Arabic", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalTitle.ForeColor = System.Drawing.Color.Red;
            this.lalTitle.Location = new System.Drawing.Point(29, 25);
            this.lalTitle.Name = "lalTitle";
            this.lalTitle.Size = new System.Drawing.Size(144, 54);
            this.lalTitle.TabIndex = 16;
            this.lalTitle.Text = "Deposit";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Traditional Arabic", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(282, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(209, 54);
            this.label3.TabIndex = 22;
            this.label3.Text = "Transaction";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // gbTrsnsaction
            // 
            this.gbTrsnsaction.BackColor = System.Drawing.Color.Black;
            this.gbTrsnsaction.Controls.Add(this.btnSave);
            this.gbTrsnsaction.Controls.Add(this.btnClose);
            this.gbTrsnsaction.Controls.Add(this.label2);
            this.gbTrsnsaction.Controls.Add(this.lalTitle);
            this.gbTrsnsaction.Controls.Add(this.llAccountInfo);
            this.gbTrsnsaction.Controls.Add(this.txtToAccount);
            this.gbTrsnsaction.Controls.Add(this.lalToAccount);
            this.gbTrsnsaction.Controls.Add(this.lalTransactionDate);
            this.gbTrsnsaction.Controls.Add(this.label5);
            this.gbTrsnsaction.Controls.Add(this.lalTransactionID);
            this.gbTrsnsaction.Controls.Add(this.txtAmount);
            this.gbTrsnsaction.Controls.Add(this.label1);
            this.gbTrsnsaction.Font = new System.Drawing.Font("Sylfaen", 12F, System.Drawing.FontStyle.Bold);
            this.gbTrsnsaction.ForeColor = System.Drawing.Color.White;
            this.gbTrsnsaction.Location = new System.Drawing.Point(635, 80);
            this.gbTrsnsaction.Name = "gbTrsnsaction";
            this.gbTrsnsaction.Size = new System.Drawing.Size(226, 540);
            this.gbTrsnsaction.TabIndex = 44;
            this.gbTrsnsaction.TabStop = false;
            this.gbTrsnsaction.Text = "Transaction";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Black;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(17, 487);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(89, 32);
            this.btnSave.TabIndex = 53;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click_1);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Black;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(123, 487);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(93, 32);
            this.btnClose.TabIndex = 44;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Black;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(13, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(148, 24);
            this.label2.TabIndex = 47;
            this.label2.Text = "Trnasaciont ID:";
            // 
            // llAccountInfo
            // 
            this.llAccountInfo.AutoSize = true;
            this.llAccountInfo.BackColor = System.Drawing.Color.Black;
            this.llAccountInfo.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llAccountInfo.LinkColor = System.Drawing.Color.Blue;
            this.llAccountInfo.Location = new System.Drawing.Point(41, 439);
            this.llAccountInfo.Name = "llAccountInfo";
            this.llAccountInfo.Size = new System.Drawing.Size(132, 19);
            this.llAccountInfo.TabIndex = 54;
            this.llAccountInfo.TabStop = true;
            this.llAccountInfo.Text = "Show Account Info";
            this.llAccountInfo.Visible = false;
            // 
            // txtToAccount
            // 
            this.txtToAccount.Location = new System.Drawing.Point(13, 403);
            this.txtToAccount.Name = "txtToAccount";
            this.txtToAccount.Size = new System.Drawing.Size(199, 29);
            this.txtToAccount.TabIndex = 52;
            this.txtToAccount.Text = "Account ID";
            this.txtToAccount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtToAccount_KeyPress);
            this.txtToAccount.Validating += new System.ComponentModel.CancelEventHandler(this.txtToAccount_Validating);
            // 
            // lalToAccount
            // 
            this.lalToAccount.AutoSize = true;
            this.lalToAccount.BackColor = System.Drawing.Color.Black;
            this.lalToAccount.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalToAccount.ForeColor = System.Drawing.Color.White;
            this.lalToAccount.Location = new System.Drawing.Point(13, 367);
            this.lalToAccount.Name = "lalToAccount";
            this.lalToAccount.Size = new System.Drawing.Size(118, 24);
            this.lalToAccount.TabIndex = 51;
            this.lalToAccount.Text = "To Account:";
            this.lalToAccount.Visible = false;
            // 
            // lalTransactionDate
            // 
            this.lalTransactionDate.AutoSize = true;
            this.lalTransactionDate.BackColor = System.Drawing.Color.Black;
            this.lalTransactionDate.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalTransactionDate.ForeColor = System.Drawing.Color.White;
            this.lalTransactionDate.Location = new System.Drawing.Point(14, 333);
            this.lalTransactionDate.Name = "lalTransactionDate";
            this.lalTransactionDate.Size = new System.Drawing.Size(40, 19);
            this.lalTransactionDate.TabIndex = 50;
            this.lalTransactionDate.Text = "[???]";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Black;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(13, 297);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(169, 24);
            this.label5.TabIndex = 49;
            this.label5.Text = "Transaction Date:";
            // 
            // lalTransactionID
            // 
            this.lalTransactionID.AutoSize = true;
            this.lalTransactionID.BackColor = System.Drawing.Color.Black;
            this.lalTransactionID.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalTransactionID.ForeColor = System.Drawing.Color.White;
            this.lalTransactionID.Location = new System.Drawing.Point(79, 136);
            this.lalTransactionID.Name = "lalTransactionID";
            this.lalTransactionID.Size = new System.Drawing.Size(40, 19);
            this.lalTransactionID.TabIndex = 48;
            this.lalTransactionID.Text = "[???]";
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(13, 239);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(199, 29);
            this.txtAmount.TabIndex = 46;
            this.txtAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmount_KeyPress);
            this.txtAmount.Validating += new System.ComponentModel.CancelEventHandler(this.txtAmount_Validating);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(13, 203);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 24);
            this.label1.TabIndex = 45;
            this.label1.Text = "Amount:";
            // 
            // ctrAccountInfoWithFilter1
            // 
            this.ctrAccountInfoWithFilter1.AccountID = -1;
            this.ctrAccountInfoWithFilter1.BackColor = System.Drawing.Color.White;
            this.ctrAccountInfoWithFilter1.Location = new System.Drawing.Point(1, 58);
            this.ctrAccountInfoWithFilter1.Name = "ctrAccountInfoWithFilter1";
            this.ctrAccountInfoWithFilter1.Size = new System.Drawing.Size(642, 562);
            this.ctrAccountInfoWithFilter1.TabIndex = 0;
            this.ctrAccountInfoWithFilter1.OnAccountSelected += new System.Action<int>(this.ctrAccountInfoWithFilter1_OnAccountSelected);
            // 
            // frmTransaction
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(862, 611);
            this.Controls.Add(this.gbTrsnsaction);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ctrAccountInfoWithFilter1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTransaction";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Transaction";
            this.Load += new System.EventHandler(this.frmTransaction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.gbTrsnsaction.ResumeLayout(false);
            this.gbTrsnsaction.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private accounts.Controls.ctrAccountInfoWithFilter ctrAccountInfoWithFilter1;
        private System.Windows.Forms.Label lalTitle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.GroupBox gbTrsnsaction;
        private System.Windows.Forms.LinkLabel llAccountInfo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtToAccount;
        private System.Windows.Forms.Label lalToAccount;
        private System.Windows.Forms.Label lalTransactionDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lalTransactionID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnClose;
    }
}
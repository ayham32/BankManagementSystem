namespace BankManagementSystem.accounts.Controls
{
    partial class ctrAccountInfo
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ctrClientCard1 = new BankManagementSystem.clients.Controls.ctrClientCard();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lalCreationDate = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lalBalance = new System.Windows.Forms.Label();
            this.cheackIsActive = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lalAccountID = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctrClientCard1
            // 
            this.ctrClientCard1.BackColor = System.Drawing.Color.White;
            this.ctrClientCard1.ClientID = -1;
            this.ctrClientCard1.Location = new System.Drawing.Point(0, 3);
            this.ctrClientCard1.Name = "ctrClientCard1";
            this.ctrClientCard1.Size = new System.Drawing.Size(638, 461);
            this.ctrClientCard1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lalCreationDate);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lalBalance);
            this.groupBox1.Controls.Add(this.cheackIsActive);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.lalAccountID);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Sylfaen", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(3, 457);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(625, 86);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Account Information";
            // 
            // lalCreationDate
            // 
            this.lalCreationDate.AutoSize = true;
            this.lalCreationDate.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalCreationDate.Location = new System.Drawing.Point(523, 48);
            this.lalCreationDate.Name = "lalCreationDate";
            this.lalCreationDate.Size = new System.Drawing.Size(33, 15);
            this.lalCreationDate.TabIndex = 13;
            this.lalCreationDate.Text = "[???]";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(160, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 19);
            this.label2.TabIndex = 10;
            this.label2.Text = "Balance:";
            // 
            // lalBalance
            // 
            this.lalBalance.AutoSize = true;
            this.lalBalance.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalBalance.Location = new System.Drawing.Point(233, 48);
            this.lalBalance.Name = "lalBalance";
            this.lalBalance.Size = new System.Drawing.Size(33, 15);
            this.lalBalance.TabIndex = 11;
            this.lalBalance.Text = "[???]";
            // 
            // cheackIsActive
            // 
            this.cheackIsActive.AutoSize = true;
            this.cheackIsActive.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.cheackIsActive.Location = new System.Drawing.Point(299, 45);
            this.cheackIsActive.Name = "cheackIsActive";
            this.cheackIsActive.Size = new System.Drawing.Size(87, 23);
            this.cheackIsActive.TabIndex = 9;
            this.cheackIsActive.Text = "Is Active";
            this.cheackIsActive.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 19);
            this.label1.TabIndex = 7;
            this.label1.Text = "Account ID:";
            // 
            // lalAccountID
            // 
            this.lalAccountID.AutoSize = true;
            this.lalAccountID.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalAccountID.Location = new System.Drawing.Point(120, 48);
            this.lalAccountID.Name = "lalAccountID";
            this.lalAccountID.Size = new System.Drawing.Size(33, 15);
            this.lalAccountID.TabIndex = 8;
            this.lalAccountID.Text = "[???]";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(407, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 19);
            this.label3.TabIndex = 12;
            this.label3.Text = "Creation Date:";
            // 
            // ctrAccountInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ctrClientCard1);
            this.Name = "ctrAccountInfo";
            this.Size = new System.Drawing.Size(650, 556);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private clients.Controls.ctrClientCard ctrClientCard1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox cheackIsActive;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lalAccountID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lalBalance;
        private System.Windows.Forms.Label lalCreationDate;
        private System.Windows.Forms.Label label3;
    }
}

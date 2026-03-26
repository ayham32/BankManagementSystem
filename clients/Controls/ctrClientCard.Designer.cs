namespace BankManagementSystem.clients.Controls
{
    partial class ctrClientCard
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
            this.ctrlPersonCardWithFilter1 = new BankManagementSystem.People.Controls.ctrlPersonCardWithFilter();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lalClientID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lalBankCard = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cheackIsActive = new System.Windows.Forms.CheckBox();
            this.lalCreatedBy = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctrlPersonCardWithFilter1
            // 
            this.ctrlPersonCardWithFilter1.BackColor = System.Drawing.Color.White;
            this.ctrlPersonCardWithFilter1.FilterEnabled = true;
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(3, 3);
            this.ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            this.ctrlPersonCardWithFilter1.ShowAddPerson = true;
            this.ctrlPersonCardWithFilter1.Size = new System.Drawing.Size(635, 335);
            this.ctrlPersonCardWithFilter1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lalCreatedBy);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cheackIsActive);
            this.groupBox1.Controls.Add(this.lalBankCard);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lalClientID);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Sylfaen", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(3, 336);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(624, 112);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Client Information";
            // 
            // lalClientID
            // 
            this.lalClientID.AutoSize = true;
            this.lalClientID.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalClientID.Location = new System.Drawing.Point(105, 59);
            this.lalClientID.Name = "lalClientID";
            this.lalClientID.Size = new System.Drawing.Size(33, 15);
            this.lalClientID.TabIndex = 3;
            this.lalClientID.Text = "[???]";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(23, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "Client ID:";
            // 
            // lalBankCard
            // 
            this.lalBankCard.AutoSize = true;
            this.lalBankCard.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalBankCard.Location = new System.Drawing.Point(246, 59);
            this.lalBankCard.Name = "lalBankCard";
            this.lalBankCard.Size = new System.Drawing.Size(33, 15);
            this.lalBankCard.TabIndex = 5;
            this.lalBankCard.Text = "[???]";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(158, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "Bank Card:";
            // 
            // cheackIsActive
            // 
            this.cheackIsActive.AutoSize = true;
            this.cheackIsActive.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.cheackIsActive.Location = new System.Drawing.Point(302, 58);
            this.cheackIsActive.Name = "cheackIsActive";
            this.cheackIsActive.Size = new System.Drawing.Size(87, 23);
            this.cheackIsActive.TabIndex = 6;
            this.cheackIsActive.Text = "Is Active";
            this.cheackIsActive.UseVisualStyleBackColor = true;
            // 
            // lalCreatedBy
            // 
            this.lalCreatedBy.AutoSize = true;
            this.lalCreatedBy.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalCreatedBy.Location = new System.Drawing.Point(528, 59);
            this.lalCreatedBy.Name = "lalCreatedBy";
            this.lalCreatedBy.Size = new System.Drawing.Size(33, 15);
            this.lalCreatedBy.TabIndex = 8;
            this.lalCreatedBy.Text = "[???]";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(395, 59);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 19);
            this.label4.TabIndex = 7;
            this.label4.Text = "Created By User:";
            // 
            // ctrClientCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ctrlPersonCardWithFilter1);
            this.Name = "ctrClientCard";
            this.Size = new System.Drawing.Size(638, 461);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private People.Controls.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lalBankCard;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lalClientID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox cheackIsActive;
        private System.Windows.Forms.Label lalCreatedBy;
        private System.Windows.Forms.Label label4;
    }
}

using BankManagementSystem.Global_Classes;
using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem.Login
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }


        private bool isHover = false;
        private int glowSize= 0; 
        private void button1_Click(object sender, EventArgs e)
        {
            Users User = Users.FindByUsernameAndPassword(txtUsername.Text, txtPassword.Text);
            if(User == null)
            {
                txtUsername.Focus();

                MessageBox.Show("Invalid Username/Password.","Wrong" , MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            if (checkBox1.Checked)
                clsLoginRegistry.RememberUserNameAndPasswordInRegistry(txtUsername.Text, txtPassword.Text);
            else
                clsLoginRegistry.RememberUserNameAndPasswordInRegistry("", "");


            if (!User.isActive)
            {
                txtUsername.Focus();

                MessageBox.Show("Your Account Is Not Active, Contact Admin.", "In Active", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsGlobal.CurrentUser = User;
            frmMain frm = new frmMain();
            frm.ShowDialog();
            this.Close();



        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string Username = "", Password = "";

            if (clsLoginRegistry.GetSortedCredentialFromRegistry(ref Username, ref Password))
            {
                txtUsername.Text = Username;
                txtPassword.Text = Password;
                checkBox1.Checked = true;
            }
            else
                checkBox1.Checked = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void brnLogin_MouseEnter(object sender, EventArgs e)
        {
            isHover = true;
            timer1.Start();
        }

        private void brnLogin_MouseLeave(object sender, EventArgs e)
        {
            isHover = false;
           
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (isHover)
            {
                if (glowSize < 10)
                    glowSize++;
            }
            else
                if (glowSize > 0)
                    glowSize--;
            this.Invalidate();
            if (glowSize == 0 || glowSize == 10)
                timer1.Stop();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (glowSize > 0)
            {
                var rect = btnLogin.Bounds;

                for (int i = 0; i < glowSize; i++)
                {
                    using (Pen pen = new Pen(Color.FromArgb(40, Color.DarkRed), 2))
                    {
                        e.Graphics.DrawRectangle(
                            pen,
                            rect.X - i,
                            rect.Y - i,
                            rect.Width + i * 2,
                            rect.Height + i * 2
                        );
                    }
                }
            }
        }

    }

}

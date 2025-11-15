using BLL;
using Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class CateringSystemLoginForm: Form
    {
        private UserInfoBLL _userInfoBLL = new UserInfoBLL();
        public CateringSystemLoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void CateringSystemLoginForm_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = CodeHelper.GetCode();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = CodeHelper.GetCode();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            UserInfoSystemLoginForm userInfoSystemLoginForm = new UserInfoSystemLoginForm();
            userInfoSystemLoginForm.ShowDialog();

        }

        //登录
        private void button1_Click(object sender, EventArgs e)
        {
            //1.接收数据
            string uname = textBox1.Text;
            string pwd = textBox2.Text;
            string code = textBox3.Text;

            //2.调用BLL
            int v = _userInfoBLL.LoginToCateringSystem(uname, pwd, code);
            //3.处理结果
            switch (v)
            {
                case 0:
                    /*label4.ForeColor = Color.Green;
                    label4.Text = "登录成功";*/
                    CateringMainForm cateringMainForm = new CateringMainForm(this);
                    cateringMainForm.Show();
                    this.Hide();
                    break;
                case 1:
                    label4.ForeColor = Color.Red;
                    label4.Text = "验证码有误";
                    break;
                case 2:
                    label4.ForeColor = Color.Red;
                    label4.Text = "用户名密码有误";
                    break;
            }
        }
    }
}

using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI//用户交互的页面、接收用户输入、展示数据
{
    public partial class UserInfoSystemLoginForm: Form
    {
        public UserInfoSystemLoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        //登录
        private void button1_Click(object sender, EventArgs e)
        {
            //1.接收数据
            string username = usernameBox.Text;
            string password = pwdBox.Text;

            //2.调用BLL（业务逻辑处理）
            UserInfoBLL userInfoBLL = new UserInfoBLL();
            int v = userInfoBLL.LoginToUserInfoSystem(username, password);

            //3.处理结果
            switch (v)
            {
                case 0:
                    /*label4.ForeColor = Color.Green;
                    label4.Text = "登录成功";*/
                    UserInfoSystemForm userInfoSystemForm = new UserInfoSystemForm(this);
                    userInfoSystemForm.Show();
                    this.Hide();
                    break;
                case 1:
                    label4.ForeColor = Color.Red;
                    label4.Text = "用户名密码有误";
                    break;
                case 2:
                    label4.ForeColor = Color.Red;
                    label4.Text = "请使用经理账号登录";
                    break;
            }
        }
    }
}

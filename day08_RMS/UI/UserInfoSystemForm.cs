using BLL;
using Model;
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
    public partial class UserInfoSystemForm : Form
    {
        private UserInfoSystemLoginForm _userInfoSystemLoginForm;
        private UserInfoBLL _userInfoBLL = new UserInfoBLL();

        public UserInfoSystemForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        public UserInfoSystemForm(UserInfoSystemLoginForm userInfoSystemLoginForm) : this()
        {
            _userInfoSystemLoginForm = userInfoSystemLoginForm;
        }

        private void UserInfoSystemForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_userInfoSystemLoginForm != null)
            {
                _userInfoSystemLoginForm.Close();
            }
        }

        private void UserInfoSystemForm_Load(object sender, EventArgs e)
        {
            InitUserInfoData();
        }

        private void InitUserInfoData()
        {
            //1.调用BLL
            DataTable dataTable = _userInfoBLL.QueryAllUserInfo();

            //2.处理结果
            dgvUserInfo.DataSource = dataTable;
        }

        //添加
        private void button1_Click(object sender, EventArgs e)
        {
            //1.接收输入的数据
            string username = textBox2.Text;
            string password = textBox3.Text;
            string realname = textBox4.Text;
            string position = radioButton1.Checked ? "员工" : "经理";
            UserInfo userInfo = new UserInfo()
            {
                Username = username,
                Password = password,
                Realname = realname,
                Position = position
            };

            //2.调用BLL
            int v = _userInfoBLL.AddUserInfo(userInfo);

            //3.处理结果
            ShowResult(v);
        }

        //双击显示要修改的数据
        private void dgvUserInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //1.获取选中的行
            DataGridViewRow dataGridViewRow = dgvUserInfo.SelectedRows[0];

            //2.获取行中数据
            string uid = dataGridViewRow.Cells[0].Value.ToString();
            string uname = dataGridViewRow.Cells[1].Value.ToString();
            string pwd = dataGridViewRow.Cells[2].Value.ToString();
            string rname = dataGridViewRow.Cells[3].Value.ToString();
            string pos = dataGridViewRow.Cells[4].Value.ToString();

            //3.填充指定位置
            textBox1.Text = uid;
            textBox2.Text = uname;
            textBox3.Text = pwd;
            textBox4.Text = rname;
            radioButton1.Checked = pos == "员工" ? true : false;
            radioButton2.Checked = pos == "经理" ? true : false;
        }

        //修改
        private void button2_Click(object sender, EventArgs e)
        {
            //1.接收输入的数据
            int uid = int.Parse(textBox1.Text);
            string username = textBox2.Text;
            string password = textBox3.Text;
            string realname = textBox4.Text;
            string position = radioButton1.Checked ? "员工" : "经理";
            UserInfo userInfo = new UserInfo()
            {
                Uid = uid,
                Username = username,
                Password = password,
                Realname = realname,
                Position = position
            };

            //2.调用BLL
            int v = _userInfoBLL.ModifyUserInfo(userInfo);

            //3.处理结果
            ShowResult(v);
        }

        //删除
        private void button3_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("是否删除，删除后不可恢复！",
                "删除提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                //1.获取选中的行
                DataGridViewRow dataGridViewRow = dgvUserInfo.SelectedRows[0];
                int uid = Convert.ToInt32(dataGridViewRow.Cells[0].Value);

                //2.调用BLL
                int v = _userInfoBLL.RemoveUserInfo(uid);

                //3.处理结果
                ShowResult(v);
            }
        }

        //手动清空内容
        private void button4_Click(object sender, EventArgs e)
        {
            ClearContent();
        }

        private void ShowResult(int v)
        {
            if (v > 0)
            {
                ClearContent();
                InitUserInfoData();
                MessageBox.Show("操作成功");
            }
        }
        private void ClearContent()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            radioButton1.Checked = true;
        }


    }
}

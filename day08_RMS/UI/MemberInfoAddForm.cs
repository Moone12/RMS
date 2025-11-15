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
    public partial class MemberInfoAddForm: Form
    {
        private MemberInfoBLL _memberInfoBLL = new MemberInfoBLL();
        public MemberInfoAddForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void MemberInfoAddForm_Load(object sender, EventArgs e)
        {
            InitMemberTypeData();
        }

        private void InitMemberTypeData()
        {
            DataTable dataTable = _memberInfoBLL.QueryMemberType();
            cmbMemType.DisplayMember = "tname";
            cmbMemType.ValueMember = "tid";
            cmbMemType.DataSource = dataTable;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            //1.接收用户输入的数据
            string mname = txtMname.Text;
            string sex = rdoMan.Checked ? "男" : "女";
            int type = Convert.ToInt32(cmbMemType.SelectedValue);
            double discount = Convert.ToDouble(txtDisount.Text);
            double money = Convert.ToDouble(txtMoney.Text);
            int ponits = Convert.ToInt32(txtPoints.Text);
            string phoneNum = txtPhoneNum.Text;
            DateTime birthday = birDate.Value;
            DateTime rDate = registDate.Value;
            DateTime eDate = endDate.Value;
            MemberInfo memberInfo = new MemberInfo()
            {
                Mname = mname,
                Gender = sex,
                Type = type,
                Discount = discount,
                Money = money,
                Points = ponits,
                PhoneNum = phoneNum,
                Birthday = birthday,
                RegistDate = rDate,
                EndDate = eDate
            };

            //2.调用BLL
            int v = _memberInfoBLL.AddMemberInfo(memberInfo);

            //3.处理结果
            if (v > 0)
            {
                MessageBox.Show("添加成功");

                //窗体以ShowDialog展示的，设置了窗体的DialogResult属性后，窗体会被自动关闭
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}

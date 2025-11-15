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
    public partial class MemberInfoUpdateForm: Form
    {
        private MemberInfoBLL _memberInfoBLL = new MemberInfoBLL();
        private MemberInfo _memberInfo;

        public MemberInfoUpdateForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public MemberInfoUpdateForm(Func<MemberInfo> func) : this()
        {
            _memberInfo = func.Invoke();
        }

        private void MemberInfoUpdateForm_Load(object sender, EventArgs e)
        {
            InitMemberTypeData();
            txtMname.Text = _memberInfo.Mname;
            rdoMan.Checked = _memberInfo.Gender == "男" ? true : false;
            rdoWomen.Checked = _memberInfo.Gender == "女" ? true : false;
            cmbMemType.SelectedValue = _memberInfo.Type.ToString();
            txtDisount.Text = _memberInfo.Discount.ToString();
            txtMoney.Text = _memberInfo.Money.ToString();
            txtPoints.Text = _memberInfo.Points.ToString();
            birDate.Value = _memberInfo.Birthday;
            txtPhoneNum.Text = _memberInfo.PhoneNum;
            registDate.Value = _memberInfo.RegistDate;
            endDate.Value = _memberInfo.EndDate;
            txtMid.Text = _memberInfo.Mid.ToString();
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
            int mid = Convert.ToInt32(txtMid.Text);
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
                Mid = mid,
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
            int v = _memberInfoBLL.UpdateMemberInfo(memberInfo);

            //3.处理结果
            if (v > 0)
            {
                MessageBox.Show("修改成功");
                //窗体以ShowDialog打开的，设置DialogResult后，窗体会被自动关闭
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}

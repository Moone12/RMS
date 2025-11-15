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
    public partial class MemberInfoMainForm: Form
    {
        private MemberInfoBLL _memberInfoBLL = new MemberInfoBLL();
        private int _pageNum = 1; //页码
        private int _pageSize = 1;  //每页显示的条数
        private int _totalPageCount;

        public MemberInfoMainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void MemberInfoMainForm_Load(object sender, EventArgs e)
        {
            object[] nums = {2, 3, 4, 5, 10, 15, 20 };
            comboBox1.Items.AddRange(nums);
            comboBox1.SelectedIndex = 0;
            _pageSize = Convert.ToInt32(comboBox1.SelectedItem);

            InitMemberInfoDate();
        }

        //初始化会员信息（分页展示）
        private void InitMemberInfoDate()
        {
            MemberInfoDTO memberInfoDTO = _memberInfoBLL.QueryByPage(_pageNum, _pageSize);
            dgvMemmber.DataSource = memberInfoDTO.DataTable;
            _totalPageCount = memberInfoDTO.TotalPageCount;
            label4.Text = _totalPageCount.ToString();
            label2.Text = _pageNum.ToString();
        }
        //上一页
        private void button2_Click(object sender, EventArgs e)
        {
            if (_pageNum > 1)
            {
                _pageNum--;
                InitMemberInfoDate();
            }
        }
        //下一页
        private void button3_Click(object sender, EventArgs e)
        {
            if (_pageNum < _totalPageCount)
            {
                _pageNum++;
                InitMemberInfoDate();
            }
        }
        //改变每页显示的条数
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            _pageSize = Convert.ToInt32(comboBox1.SelectedItem);
            InitMemberInfoDate();
        }

        //展示添加会员页面
        private void btnAddMemMber_Click(object sender, EventArgs e)
        {
            MemberInfoAddForm memberInfoAddForm = new MemberInfoAddForm();
            DialogResult dialogResult = memberInfoAddForm.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                InitMemberInfoDate(); 
            }
        }

        //展示修改会员页面
        private void btnUpdateMember_Click(object sender, EventArgs e)
        {
            MemberInfoUpdateForm memberInfoUpdateForm = new MemberInfoUpdateForm(GetSelecrRowData);
            DialogResult dialogResult = memberInfoUpdateForm.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                InitMemberInfoDate();
            }
        }
        private MemberInfo GetSelecrRowData()
        {
            DataGridViewRow dataGridViewRow = dgvMemmber.SelectedRows[0];
            int mid = Convert.ToInt32(dataGridViewRow.Cells[0].Value);
            string mname = dataGridViewRow.Cells[1].Value.ToString();
            string gender = dataGridViewRow.Cells[2].Value.ToString();
            int type = Convert.ToInt32(dataGridViewRow.Cells[3].Value);
            double discount = Convert.ToDouble(dataGridViewRow.Cells[4].Value);
            double money = Convert.ToDouble(dataGridViewRow.Cells[5].Value);
            int ponits = Convert.ToInt32(dataGridViewRow.Cells[6].Value);
            DateTime birthday = Convert.ToDateTime(dataGridViewRow.Cells[7].Value);
            string phoneNum = dataGridViewRow.Cells[8].Value.ToString();
            DateTime rDate = Convert.ToDateTime(dataGridViewRow.Cells[9].Value);
            DateTime eDate = Convert.ToDateTime(dataGridViewRow.Cells[10].Value);

            MemberInfo memberInfo = new MemberInfo()
            {
                Mid = mid,
                Mname = mname,
                Gender = gender,
                Type = type,
                Discount = discount,
                Money = money,
                Points = ponits,
                PhoneNum = phoneNum,
                Birthday = birthday,
                RegistDate = rDate,
                EndDate = eDate
            };

            return memberInfo;
        }

        //删除会员
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("是否删除？", "提示信息",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Hand) == DialogResult.OK)
            {
                int mid = Convert.ToInt32(dgvMemmber.SelectedRows[0].Cells[0].Value);
                int v = _memberInfoBLL.RemoveMemberInfo(mid);
                if (v > 0)
                {
                    MessageBox.Show("删除成功");
                    InitMemberInfoDate();
                }
            }
        }

        //查找
        private void button5_Click(object sender, EventArgs e)
        {
            //1.接收查询的内容
            string content = textBox1.Text;

            //2.调用BLL
            DataTable dataTable = _memberInfoBLL.QueryBySearch(content);

            //3.处理结果
            dgvMemmber.DataSource = dataTable;
        }

        //回收站
        private void button1_Click(object sender, EventArgs e)
        {
            //1.调用BLL
            DataTable dataTable = _memberInfoBLL.QueryByRemove();

            //2.处理结果
            dgvMemmber.DataSource = dataTable;
        }
    }
}

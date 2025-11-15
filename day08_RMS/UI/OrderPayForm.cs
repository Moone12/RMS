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
    public partial class OrderPayForm: Form
    {
        private MemberInfoBLL _memberInfoBLL = new MemberInfoBLL();
        private OrderInfoBLL _orderInfoBLL = new OrderInfoBLL();
        private OrderInfoDTO _orderInfoDTO;
        private int _mid;

        public OrderPayForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public OrderPayForm(Func<OrderInfoDTO> func) : this()
        {
            _orderInfoDTO = func.Invoke();
            label2.Text = _orderInfoDTO.OrderId.ToString();
            label3.Text = _orderInfoDTO.DeskName;
            label5.Text = _orderInfoDTO.Money.ToString();
        }

        private void OrderPayForm_Load(object sender, EventArgs e)
        {
            InitMemberData();
            InitProductData();
        }

        //检索会员信息
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string pnum = textBox1.Text;
            if (pnum.Length == 4)
            {
                DataTable dataTable = _memberInfoBLL.QueryByPhoneNum(pnum);
                if (dataTable.Rows.Count > 0) //是会员
                {
                    DataRow dataRow = dataTable.Rows[0];
                    label16.Text = dataRow[1].ToString();
                    label8.Text = dataRow[5].ToString();
                    label10.Text = dataRow[4].ToString();
                    label14.Text = (Convert.ToInt32(label5.Text) * Convert.ToInt32(dataRow[4]) * 0.1).ToString();
                    _mid = Convert.ToInt32(dataRow[0]);
                }
                else //非会员
                {
                    InitMemberData();
                }
              }
            else
            {
                InitMemberData();
            }
            
        }

        private void InitMemberData()
        {
            label16.Text = "无";
            label8.Text = "无";
            label10.Text = "无";
            label13.Text = label5.Text;
            label14.Text = label5.Text;
        }

        private void InitProductData()
        {
            DataTable dataTable = _orderInfoBLL.QueryOrderProduct(_orderInfoDTO.OrderId);

            dgvROrderProduct.DataSource = dataTable;
        }

        //结账
        private void button1_Click(object sender, EventArgs e)
        {
            //1.获取数据
            string money = label14.Text;
            string discount = label10.Text;

            //2.调用BLL
            int v = _orderInfoBLL.OrderPay(_mid, _orderInfoDTO.OrderId, _orderInfoDTO.DeskId, money, discount);

            //3.处理结果
            if (label16.Text == "无")
            {
                MessageBox.Show($"请扫码支付 {label14.Text} 元");
            }
            else
            {
                MessageBox.Show($"会员结账成功扣减 {label14.Text} 元");
            }
            if (v > 0)
            {
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}

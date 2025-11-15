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
    public partial class OrderAddForm: Form
    {
        private OrderInfoDTO _orderInfoDTO;
        private OrderInfoBLL _orderInfoBLL = new OrderInfoBLL();
        public OrderAddForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public void GetValue(object sender, EventArgs e)
        {
            txtDescription.Clear();
            txtPersonCount.Clear();
            _orderInfoDTO = e as OrderInfoDTO;
            label6.Text = _orderInfoDTO.RoomName;
            label7.Text = _orderInfoDTO.DeskName;
            label10.Text = _orderInfoDTO.RoomMinConsumption.ToString();
        }

        //下单
        private void btnOK_Click(object sender, EventArgs e)
        {
            int did = _orderInfoDTO.DeskId;
            OrderInfo orderInfo = new OrderInfo()
            {
                Remark = txtDescription.Text,
                NumberOfDiners = Convert.ToInt32(txtPersonCount.Text)
            };
            int v = _orderInfoBLL.AddOrder(did, 1, orderInfo, out int orderId);
            _orderInfoDTO.OrderId = orderId;

            if (v > 0)
            {
                MessageBox.Show("下订单成功");
                this.DialogResult = DialogResult.OK;
            }

            if (ckbMeal.Checked) //勾选了添加商品
            {
                OrderAddProductForm orderAddProductForm = new OrderAddProductForm(SetValue);
                orderAddProductForm.ShowDialog();
            }
        }
        public OrderInfoDTO SetValue()
        {
            return _orderInfoDTO;
        }
    }
}

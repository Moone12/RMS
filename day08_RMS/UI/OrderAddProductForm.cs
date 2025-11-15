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
    public partial class OrderAddProductForm: Form
    {
        private OrderInfoDTO _orderInfoDTO;
        private ProductInfoBLL _productInfoBLL = new ProductInfoBLL();
        private OrderInfoBLL _orderInfoBLL = new OrderInfoBLL();

        public OrderAddProductForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        public OrderAddProductForm(Func<OrderInfoDTO> func) : this()
        {
            _orderInfoDTO = func.Invoke();
            label10.Text = _orderInfoDTO.RoomName;
            label9.Text = _orderInfoDTO.DeskName;
        }

        private void OrderAddProductForm_Load(object sender, EventArgs e)
        {
            InitDgvProductData();
            InitTreeViewProductData();
            InitOrderProductData();
            InitTotalCountAndPriceData();
        }

        private void InitDgvProductData()
        {
            DataTable dataTable = _productInfoBLL.QueryAllProductInfo();
            dgvProductInfo.DataSource = dataTable;
        }

        private void InitTreeViewProductData()
        {
            DataTable dataTable = _productInfoBLL.QueryAllCategory();
            foreach (DataRow categoryInfo in dataTable.Rows)
            {
                TreeNode treeNode = new TreeNode(categoryInfo[1].ToString());
                DataTable dataTable1 = _productInfoBLL.QueryByCid(Convert.ToInt32(categoryInfo[0]));
                foreach (DataRow productInfo in dataTable1.Rows)
                {
                    TreeNode treeNode1 = new TreeNode(productInfo[2].ToString());
                    treeNode.Nodes.Add(treeNode1);
                }
                tvCategory.Nodes.Add(treeNode);
            }
        }

        //检索商品
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;

            //1.接收数据
            string content = txtSearch.Text;

            //2.调用BLL
            DataTable dataTable = _productInfoBLL.QueryBySpellOrId(content);

            //3.处理结果
            dgvProductInfo.DataSource = dataTable;
        }

        //订单添加商品
        private void dgvProductInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //1.获取相关数据
            int orderId = _orderInfoDTO.OrderId;
            int proId = Convert.ToInt32(dgvProductInfo.SelectedRows[0].Cells[0].Value);

            //2.调用BLL
            int v = _orderInfoBLL.OrderAddProduct(orderId, proId);

            //3.处理结果
            if (v > 0)
            {
                InitOrderProductData();
                InitTotalCountAndPriceData();
            }
        }

        //退菜
        private void btnDeleteRorderPro_Click(object sender, EventArgs e)
        {
            //1.获取数据
            int orderId = _orderInfoDTO.OrderId;
            int proId = Convert.ToInt32(dgvROrderProduct.SelectedRows[0].Cells[0].Value);
            int index = dgvROrderProduct.SelectedRows[0].Index;
            Console.WriteLine(index);

            //2.调用BLL
            int v = _orderInfoBLL.RemoveOrderProduct(orderId, proId);

            //3.处理结果
            if (v > 0)
            {
                InitOrderProductData();

                try
                {
                    dgvROrderProduct.Rows[0].Selected = false;
                    dgvROrderProduct.Rows[index].Selected = true;
                    InitTotalCountAndPriceData();
                }
                catch
                {
                    try
                    {
                        dgvROrderProduct.Rows[index - 1].Selected = true;

                        InitTotalCountAndPriceData();
                    }
                    catch { }
                }
            }
        }
        private void InitOrderProductData()
        {
            DataTable dataTable = _orderInfoBLL.QueryOrderProduct(_orderInfoDTO.OrderId);
            dgvROrderProduct.DataSource = dataTable;
        }

        private void InitTotalCountAndPriceData()
        {
            _orderInfoBLL.QueryOrderProductTotalCountAndPrice(_orderInfoDTO.OrderId, out int totalCount, out int totalPrice);
            lblCount.Text = totalCount.ToString();
            lblMoney.Text = totalPrice.ToString();
        }
    }
}

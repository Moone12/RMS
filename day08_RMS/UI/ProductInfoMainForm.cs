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
    public partial class ProductInfoMainForm: Form
    {
        private ProductInfoBLL _productInfoBLL = new ProductInfoBLL();
        private CategoryInfoUpdateForm _categoryInfoUpdateForm = new CategoryInfoUpdateForm();

        public ProductInfoMainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void ProductInfoMainForm_Load(object sender, EventArgs e)
        {
            InitCategoryInfo();
            InitProductInfo();
        }

        private void InitCategoryInfo()
        {
            //1.调用BLL
            DataTable dataTable = _productInfoBLL.QueryAllCategory();
            //2.处理结果
            dgvCategoryInfo.DataSource = dataTable;
        }

        private void InitProductInfo()
        {
            //1.获取类别中选中的行
            int cid = Convert.ToInt32(dgvCategoryInfo.SelectedRows[0].Cells[0].Value);

            //2.调用BLL
            DataTable dataTable = _productInfoBLL.QueryByCid(cid);

            //3.处理结果
            dgvProductInfo.DataSource = dataTable;
        }

        private void dgvCategoryInfo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            InitProductInfo();
        }

        private void btnShowAllProductInfo_Click(object sender, EventArgs e)
        {
            //1.调用BLL
            DataTable dataTable = _productInfoBLL.QueryAllProductInfo();
            //2.处理结果
            dgvProductInfo.DataSource = dataTable;
        }

        //删除类别
        private void benDeleteCategory_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("是否删除类别?", "提示", 
                MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
            {
                //1.获取类别中选中的行
                int cid = Convert.ToInt32(dgvCategoryInfo.SelectedRows[0].Cells[0].Value);

                //2.调用BLL
                CategoryInfo categoryInfo = new CategoryInfo() { CatId = cid };
                int v = _productInfoBLL.UpdateCategory(categoryInfo, 3);

                //3.处理结果
                if (v > 1)
                {
                    InitCategoryInfo();
                    InitProductInfo();
                    MessageBox.Show("类别及对应的商品删除成功");
                }
            }
        }

        //添加类别
        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            CategoryInfoUpdateForm categoryInfoUpdateForm = new CategoryInfoUpdateForm();
            categoryInfoUpdateForm.Text = "添加";
            categoryInfoUpdateForm.BackColor = Color.AliceBlue;
            Button button = categoryInfoUpdateForm.Controls["button1"] as Button;
            button.BackColor = Color.Coral;
            button.Text = "添加";
            DialogResult dialogResult = categoryInfoUpdateForm.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                InitCategoryInfo();
            }
        }

        //1.自定义事件
        public EventHandler SetValueEvent;

        //修改类别
        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            DataGridViewRow dataGridViewRow = dgvCategoryInfo.SelectedRows[0];
            int cid = Convert.ToInt32(dataGridViewRow.Cells[0].Value);
            string cname = dataGridViewRow.Cells[1].Value.ToString();
            string remark = dataGridViewRow.Cells[2].Value.ToString();
            DateTime rdate = Convert.ToDateTime(dataGridViewRow.Cells[4].Value);
            CategoryInfo categoryInfo = new CategoryInfo()
            {
                CatId = cid,
                CatName = cname,
                Remark = remark,
                SubTime = rdate
            };

            _categoryInfoUpdateForm.Text = "修改";
            _categoryInfoUpdateForm.BackColor = Color.Pink;
            Button button = _categoryInfoUpdateForm.Controls["button1"] as Button;
            button.BackColor = Color.AntiqueWhite;
            button.Text = "修改";

            //2.注册事件
            if (SetValueEvent == null)
            {
                SetValueEvent += _categoryInfoUpdateForm.GetValue;
            }

            //3.发布事件
            SetValueEvent.Invoke(this, categoryInfo);

            DialogResult dialogResult = _categoryInfoUpdateForm.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                InitCategoryInfo();
            }
        }

        //检索商品
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //1.接收数据
            string text = txtSearch.Text;

            //2.调用BLL
            DataTable dataTable = _productInfoBLL.QueryByPname(text);

            //3.处理结果
            dgvProductInfo.DataSource = dataTable;
        }
    }
}

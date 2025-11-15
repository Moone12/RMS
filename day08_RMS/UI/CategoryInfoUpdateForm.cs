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
    public partial class CategoryInfoUpdateForm: Form
    {
        private ProductInfoBLL _productInfoBLL = new ProductInfoBLL();
        public CategoryInfoUpdateForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public void GetValue(object sender, EventArgs e)
        {
            if (e is CategoryInfo categoryInfo)
            {
                txtCid.Text = categoryInfo.CatId.ToString();
                txtCname.Text = categoryInfo.CatName;
                txtDesc.Text = categoryInfo.Remark;
                registDate.Value = categoryInfo.SubTime;
            }
        }

        //添加 | 修改
        private void button1_Click(object sender, EventArgs e)
        {
            int i = 0;
            string text = this.Text;
            string cname = txtCname.Text;
            string remark = txtDesc.Text;
            DateTime rdate = registDate.Value;
            CategoryInfo categoryInfo = new CategoryInfo()
            {
                CatName = cname,
                Remark = remark,
                SubTime = rdate
            };

            switch (text)
            {
                case "添加":
                    i = _productInfoBLL.UpdateCategory(categoryInfo, 1);
                    break;
                case "修改":
                    categoryInfo.CatId = Convert.ToInt32(txtCid.Text);
                    i = _productInfoBLL.UpdateCategory(categoryInfo, 2);
                    break;
            }

            if (i > 0)
            {
                MessageBox.Show(text + "成功");
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}

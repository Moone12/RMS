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
    public partial class Form3: Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            ShowLargeIcon();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            ShowLargeIcon();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowSmallIcon();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            ShowList();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowDetails();
        }

        private void ShowLargeIcon()
        {
            listView1.Items.Clear();
            //大图标展示
            listView1.View = View.LargeIcon;
            //指定图标集
            listView1.LargeImageList = imageList1;
            //为ListView添加项
            for (int i = 0; i < imageList1.Images.Count; i++)
            {
                //创建列表视图项
                ListViewItem listViewItem = new ListViewItem("图片" + i);
                listViewItem.ImageIndex = i;
                listView1.Items.Add(listViewItem);
            }
        }

        private void ShowSmallIcon()
        {
            listView1.Items.Clear();

            listView1.View = View.SmallIcon;
            listView1.SmallImageList = imageList2;
            for (int i = 0; i < imageList2.Images.Count; i++)
            {
                ListViewItem listViewItem = new ListViewItem("图片"+i);
                listViewItem.ImageIndex = i;
                listView1.Items.Add(listViewItem);
            }
        }

        private void ShowList()
        {
            listView1.Items.Clear();

            listView1.View = View.List;
            listView1.SmallImageList = imageList2;
            for (int i = 0; i < imageList2.Images.Count; i++)
            {
                ListViewItem listViewItem = new ListViewItem("图片" + i);
                listViewItem.ImageIndex = i;
                listView1.Items.Add(listViewItem);
            }
        }

        private void ShowDetails()
        {
            listView1.Items.Clear();

            listView1.View = View.Details;
            listView1.SmallImageList = imageList2;

            listView1.Columns.Add("名称", 150);
            listView1.Columns.Add("修改日期", 300);
            listView1.Columns.Add("类型", 150);
            listView1.Columns.Add("大小", 150);

            for (int i = 0; i < imageList2.Images.Count; i++)
            {
                ListViewItem viewItem = new ListViewItem("图片" + i);
                viewItem.ImageIndex = i;
                viewItem.SubItems.Add(DateTime.Now.ToString());
                viewItem.SubItems.Add("图片");
                viewItem.SubItems.Add("2kb");

                listView1.Items.Add(viewItem);
            }
        }

        private void 大图标ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLargeIcon();
        }

        private void 小图标ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowSmallIcon();
        }

        private void 列表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowList();
        }

        private void 详细信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowDetails();
        }

        private void 大图标ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowLargeIcon();
        }

        private void 小图标ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowSmallIcon();
        }

        private void 列表ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowList();
        }

        private void 详细信息ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowDetails();
        }
    }
}

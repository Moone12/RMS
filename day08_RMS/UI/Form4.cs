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
    public partial class Form4: Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            TreeNode treeNode1 = new TreeNode("一级菜单1");
            treeNode1.Nodes.Add("二级菜单1");
            treeNode1.Nodes.Add("二级菜单2");
            treeNode1.Nodes.Add("二级菜单3");

            TreeNode treeNode2 = new TreeNode("一级菜单2");
            TreeNode treeNode3 = new TreeNode("一级菜单3");

            treeView1.Nodes.Add(treeNode1);
            treeView1.Nodes.Add(treeNode2);
            treeView1.Nodes.Add(treeNode3);

        }
    }
}

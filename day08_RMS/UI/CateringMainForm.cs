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
    public partial class CateringMainForm : Form
    {
        private CateringSystemLoginForm _cateringSystemLoginForm;
        private RoomInfoBLL _roomInfoBLL = new RoomInfoBLL();
        private DeskInfoBLL _deskInfoBLL = new DeskInfoBLL();
        private OrderAddForm _orderAddForm = new OrderAddForm();
        private OrderInfoBLL _orderInfoBLL = new OrderInfoBLL();
        private OrderInfoDTO _orderInfoDTO;

        public CateringMainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public CateringMainForm(CateringSystemLoginForm cateringSystemLoginForm) : this()
        {
            _cateringSystemLoginForm = cateringSystemLoginForm;
        }

        private void CateringMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_cateringSystemLoginForm != null)
            {
                _cateringSystemLoginForm.Close();
            }
        }

        //展示会员管理页面
        private void btnMemmber_Click(object sender, EventArgs e)
        {
            MemberInfoMainForm memberInfoMainForm = new MemberInfoMainForm();
            memberInfoMainForm.ShowDialog();
        }

        //展示商品管理页面
        private void btnCategory_Click(object sender, EventArgs e)
        {
            ProductInfoMainForm productInfoMainForm = new ProductInfoMainForm();
            productInfoMainForm.ShowDialog();
        }

        private void CateringMainForm_Load(object sender, EventArgs e)
        {
            InitRoomInfoData();

            InitDeskInfoData();
        }

        //初始化选项卡（包房数据）
        private void InitRoomInfoData()
        {
            DataTable dataTable = _roomInfoBLL.QueryAll();
            foreach (DataRow roomInfo in dataTable.Rows)
            {
                TabPage tabPage = new TabPage(roomInfo[1].ToString());
                tabPage.Tag = roomInfo;
                //创建ListView控件
                ListView listView = new ListView();
                listView.Dock = DockStyle.Fill; //填充父容器
                //将ListView控件添加到tabpage
                tabPage.Controls.Add(listView);
                tabControl.TabPages.Add(tabPage);
            }
        }

        //选中了选项卡（选中了包房）
        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            InitDeskInfoData();
        }

        private void InitDeskInfoData()
        {
            //1.获取选中的选项卡(包房)
            TabPage selectedTab = tabControl.SelectedTab;
            DataRow roomInfo = selectedTab.Tag as DataRow;
            int rid = Convert.ToInt32(roomInfo[0]);

            //2.调用BLL
            DataTable dataTable = _deskInfoBLL.QueryDeskInfo(rid);

            //3.处理结果
            ListView listView = selectedTab.Controls[0] as ListView;
            listView.Items.Clear();
            listView.View = View.LargeIcon;
            listView.LargeImageList = imageList1;

            foreach (DataRow deskInfo in dataTable.Rows)
            {
                string deskName = deskInfo[2].ToString();
                ListViewItem listViewItem = new ListViewItem(deskName);
                listViewItem.Tag = deskInfo;
                int deskState = Convert.ToInt32(deskInfo[4]);
                if (deskState == 0)
                {
                    listViewItem.ImageIndex = 0;
                }
                else
                {
                    listViewItem.ImageIndex = 1;
                }

                listView.Items.Add(listViewItem);
            }
        }

        //1.定义事件
        public EventHandler SetValueEvent;

        //开单
        private void btnBiling_Click(object sender, EventArgs e)
        {
            //1.获取选中的标签页tabpage（包房）
            TabPage selectedTab = tabControl.SelectedTab;
            DataRow roomInfo = selectedTab.Tag as DataRow;

            //2.获取包房中的listview（展示餐桌）
            ListView listView = selectedTab.Controls[0] as ListView;
            int count = listView.SelectedItems.Count;

            //3.判断是否选中了餐桌
            if (count == 0)
            {
                MessageBox.Show("请先选择就餐的餐桌!");
                return;
            }

            //4.判断餐桌的状态
            ListViewItem listViewItem = listView.SelectedItems[0];
            DataRow deskInfo = listViewItem.Tag as DataRow;
            if (Convert.ToInt32(deskInfo[4]) == 1)
            {
                MessageBox.Show("餐桌已经开单了~");
                return;
            }

            //5.允许开单
            //5.1订阅事件
            if (SetValueEvent == null)
            {
                SetValueEvent += _orderAddForm.GetValue;
            }

            OrderInfoDTO orderInfoDTO = new OrderInfoDTO()
            {
                RoomId = Convert.ToInt32(roomInfo[0]),
                RoomName = roomInfo[1].ToString(),
                RoomMinConsumption = Convert.ToInt32(roomInfo[2]),
                DeskId = Convert.ToInt32(deskInfo[0]),
                DeskName = deskInfo[2].ToString(),
            };


            //5.2发布事件
            SetValueEvent.Invoke(this, orderInfoDTO);

            //5.3打开开单页面
            DialogResult dialogResult = _orderAddForm.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                InitDeskInfoData();
            }
        }

        //增加消费
        private void btnMoney_Click(object sender, EventArgs e)
        {
            bool v = SelectDesk();
            if (v)
            {
                //打开订单添加商品的窗体
                OrderAddProductForm orderAddProductForm = new OrderAddProductForm(SetValue);
                orderAddProductForm.ShowDialog();
            }
        }

        //结账
        private void btnJieZhang_Click(object sender, EventArgs e)
        {
            bool v = SelectDesk();
            if (v)
            {
                _orderInfoBLL.QueryOrderProductTotalCountAndPrice(_orderInfoDTO.OrderId, out int totalCount, out int totalPrice);
                _orderInfoDTO.Money = totalPrice;
                OrderPayForm orderPayForm = new OrderPayForm(SetValue);
                DialogResult dialogResult = orderPayForm.ShowDialog();
                if (dialogResult == DialogResult.OK)
                {
                    InitDeskInfoData();
                }
            }
        }

        //是否选中下单餐桌处理
        private bool SelectDesk()
        {
            //1.判断是否选中了餐桌
            //1.1获取选项卡（包房）
            TabPage selectedTab = tabControl.SelectedTab;
            DataRow roomInfo = selectedTab.Tag as DataRow;

            //1.2获取选中桌子数量
            ListView listView = selectedTab.Controls[0] as ListView;
            int count = listView.SelectedItems.Count;
            //1.3判断
            if (count == 0)
            {
                MessageBox.Show("请先选中餐桌！");
                return false;
            }

            //2.判断餐桌是否为已经下单
            ListViewItem listViewItem = listView.SelectedItems[0];
            DataRow deskInfo = listViewItem.Tag as DataRow;

            if (Convert.ToInt32(deskInfo[4]) == 0)
            {
                MessageBox.Show("请选中已经下单的餐桌~");
                return false;
            }

            int orderId = _orderInfoBLL.QueryNewOrderId(Convert.ToInt32(deskInfo[0]));
            _orderInfoDTO = new OrderInfoDTO()
            {
                RoomId = Convert.ToInt32(roomInfo[0]),
                RoomName = roomInfo[1].ToString(),
                DeskId = Convert.ToInt32(deskInfo[0]),
                DeskName = deskInfo[2].ToString(),
                OrderId = orderId
            };

            return true;
        }

        public OrderInfoDTO SetValue()
        {
            return _orderInfoDTO;
        }

       
    }
}

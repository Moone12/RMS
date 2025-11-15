using Dal;
using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class OrderInfoBLL
    {
        public int AddOrder(int did, int state, OrderInfo orderInfo, out int orderId)
        {
            int i = 0;
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            sQLiteHelper.BeginTransaction();
            DeskInfoDAL deskInfoDAL = new DeskInfoDAL();
            OrderInfoDAL orderInfoDAL = new OrderInfoDAL();

            try
            {
                i = deskInfoDAL.UpdateState(did, state, sQLiteHelper);

                orderId = orderInfoDAL.Insert(orderInfo, sQLiteHelper);
                
                i += orderInfoDAL.InsertDeskOrder(did, orderId, sQLiteHelper);
                sQLiteHelper.Commit();
                return i;
            }
            catch
            {
                sQLiteHelper.Rollback();
                orderId = 0;
                return 0;
            }
        }

        public int OrderAddProduct(int orderId, int proId)
        {
            int i = 0;
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            OrderInfoDAL orderInfoDAL = new OrderInfoDAL();
            sQLiteHelper.BeginTransaction();
            object obj = orderInfoDAL.SelectProductCount(orderId, proId, sQLiteHelper);
            try
            {
                if (obj == null) //添加 数量为1
                {
                    i = orderInfoDAL.InsertOrderProduct(orderId, proId, sQLiteHelper);
                }
                else //修改数量
                {
                    int count = Convert.ToInt32(obj);
                    i = orderInfoDAL.UpdateOrderProductCount(orderId, proId, count + 1, sQLiteHelper);
                }

                sQLiteHelper.Commit();
            }
            catch
            {
                sQLiteHelper.Rollback();
            }
           
            return i;
        }

        public DataTable QueryOrderProduct(int orderId)
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            OrderInfoDAL orderInfoDAL = new OrderInfoDAL();
            DataTable dataTable = orderInfoDAL.SelectOrderProduct(orderId, sQLiteHelper);
            sQLiteHelper.Close();
            return dataTable;
        }

        public int RemoveOrderProduct(int orderId, int proId)
        {
            int i = 0;
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            OrderInfoDAL orderInfoDAL = new OrderInfoDAL();
            try
            {
                object obj = orderInfoDAL.SelectProductCount(orderId, proId, sQLiteHelper);
                int count = Convert.ToInt32(obj);
                if (count > 1)
                {
                    i = orderInfoDAL.UpdateOrderProductCount(orderId, proId, count - 1, sQLiteHelper);
                }
                else
                {
                    i = orderInfoDAL.UpdateOrderProductFlag(orderId, proId, sQLiteHelper);
                }
                sQLiteHelper.Commit();
            }
            catch
            {
                sQLiteHelper.Rollback();
            }

            return i;
        }

        public void QueryOrderProductTotalCountAndPrice(int orderId, out int totalCount, out int totalPrice)
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            OrderInfoDAL orderInfoDAL = new OrderInfoDAL();
            try
            {
                totalCount = Convert.ToInt32(orderInfoDAL.SelectOrderProductTotalCount(orderId, sQLiteHelper));
            }
            catch
            {
                totalCount = 0;
            }

            try
            {
                totalPrice = Convert.ToInt32(orderInfoDAL.SelectOrderProductTotalPrice(orderId, sQLiteHelper));
            }
            catch
            {
                totalPrice = 0;
            }
            sQLiteHelper.Close();
        }

        public int QueryNewOrderId(int deskId)
        {
            int i = 0;
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            OrderInfoDAL orderInfoDAL = new OrderInfoDAL();
            object v = orderInfoDAL.SelectNewOrderId(deskId, sQLiteHelper);
            return Convert.ToInt32(v);
        }

        public int OrderPay(int mid, int oid, int did, string money, string discount)
        {
            int i = 0;
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            sQLiteHelper.BeginTransaction();
            try
            {
                if (int.TryParse(discount, out int dis)) //会员
                {
                    //1.修改会员余额，积分
                    MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
                    i += memberInfoDAL.UpdateMemberInfo(mid, int.Parse(money), sQLiteHelper);
                }
                OrderInfoDAL orderInfoDAL = new OrderInfoDAL();
                DeskInfoDAL deskInfoDAL = new DeskInfoDAL();
                //2.修改订单信息
                i += orderInfoDAL.UpdateOrder(int.Parse(money), dis, oid, sQLiteHelper);
                //3.修改餐桌状态
                i +=deskInfoDAL.UpdateState(did, 0, sQLiteHelper);
                sQLiteHelper.Commit();
                return i;
            }
            catch
            {
                sQLiteHelper.Rollback();
                return 0;
            }
        }
    }
}

using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class OrderInfoDAL
    {
        //1.添加订单
        public int Insert(OrderInfo orderInfo, SQLiteHelper sQLiteHelper)
        {
            string sql = "insert into OrderInfo(OrderState, subtime, remark, NumberOfDiners, delflag) " +
                "values(0, @stime, @remark, @nod, 0); select last_insert_rowid();";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@remark", orderInfo.Remark),
                new SQLiteParameter("@nod", orderInfo.NumberOfDiners),
                new SQLiteParameter("@stime", DateTime.Now),
            };
            return Convert.ToInt32(sQLiteHelper.ExecuteScalar(sql, sQLiteParameters));
        }


        //2.添加订单和桌子中间表
        public int InsertDeskOrder(int did, int oid, SQLiteHelper sQLiteHelper)
        {
            string sql = "insert into order_desk(orderId, deskId) values(@oid,@did);";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@oid", oid),
                new SQLiteParameter("@did", did)
            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }

        //3.查询指定订单编号中指定商品数量
        public object SelectProductCount(int orderId, int proId, SQLiteHelper sQLiteHelper)
        {
            string sql = "select procount from Order_Product where orderid = @oid and proid = @pid and delflag = 0;";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@oid", orderId),
                new SQLiteParameter("@pid", proId)
            };
            return sQLiteHelper.ExecuteScalar(sql, sQLiteParameters);
        }

        //4.订单添加商品
        public int InsertOrderProduct(int orderId, int proId, SQLiteHelper sQLiteHelper)
        {
            string sql = "insert into order_product(orderid, proid, procount, subtime) " +
                "values(@oid, @pid, @pcount, @stime)";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@oid", orderId),
                new SQLiteParameter("@pid", proId),
                new SQLiteParameter("@pcount", 1),
                new SQLiteParameter("@stime", DateTime.Now),
            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }

        //5.修改订单中商品数量
        public int UpdateOrderProductCount(int orderId, int proId, int count, SQLiteHelper sQLiteHelper)
        {
            string sql = "update Order_Product set proCount = @pcount where orderid = @oid and proid = @pid;";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@oid", orderId),
                new SQLiteParameter("@pid", proId),
                new SQLiteParameter("@pcount", count)
            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }

        //6.查询当前订单中所有商品信息
        public DataTable SelectOrderProduct(int orderId, SQLiteHelper sQLiteHelper)
        {
            string sql = "select p.proid, proname, proprice, procount, prounit, proprice*procount totalPrice, catname, op.subtime " +
                "from ProductInfo p join Order_Product op on p.proid = op.proid " +
                "join CategoryInfo c on p.catid = c.catid where orderid = @oid and op.delflag = 0;";
            return sQLiteHelper.FillDataTable(sql, new SQLiteParameter("@oid", orderId));
        }

        //7.修改订单商品flag
        public int UpdateOrderProductFlag(int orderId, int proId, SQLiteHelper sQLiteHelper)
        {
            string sql = "update Order_Product set delflag = 1 where orderId = @oid and proId = @pid;";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@oid", orderId),
                new SQLiteParameter("@pid", proId)
            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }

        //8.查询订单商品数量
        public object SelectOrderProductTotalCount(int orderId, SQLiteHelper sQLiteHelper)
        {
            string sql = "select sum(proCount) from Order_Product  where orderid = @oid and delflag = 0;";
            return sQLiteHelper.ExecuteScalar(sql, new SQLiteParameter("@oid", orderId));
        }

        //9.查询订单商品总价
        public object SelectOrderProductTotalPrice(int orderId, SQLiteHelper sQLiteHelper)
        {
            string sql = "select sum(proprice*procount) from ProductInfo p join Order_Product op on p.proid = op.proid where orderid = @oid and op.delflag = 0;";
            return sQLiteHelper.ExecuteScalar(sql, new SQLiteParameter("@oid", orderId));
        }

        //10.查询餐桌最新的订单id
        public object SelectNewOrderId(int deskId, SQLiteHelper sQLiteHelper)
        {
            string sql = "select orderid from Order_Desk where deskid = @did order by orderid desc limit 1;";
            return sQLiteHelper.ExecuteScalar(sql, new SQLiteParameter("@did", deskId));
        }

        //11.修改订单
        public int UpdateOrder(int money, int discount, int oid, SQLiteHelper sQLiteHelper)
        {
            string sql = "update OrderInfo set orderstate = @ostate, endtime = @etime, " +
                "ordermoney = @omoney, discount = @dis where orderid = @oid;";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@ostate", 1),
                new SQLiteParameter("@etime", DateTime.Now),
                new SQLiteParameter("@omoney", money),
                new SQLiteParameter("@dis", discount),
                new SQLiteParameter("@oid", oid)

            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }
    }
}

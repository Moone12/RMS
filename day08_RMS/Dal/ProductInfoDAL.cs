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
    public class ProductInfoDAL
    {
        //1.查询所有商品类别
        public DataTable SelectAllCategory(SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from CategoryInfo where delFlag = 0;";
            return sQLiteHelper.FillDataTable(sql);
        }

        //2.查询指定类别下的商品信息
        public DataTable SelectByCid(int cid, SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from ProductInfo where delFlag = 0 and CatId = @cid;";
            return sQLiteHelper.FillDataTable(sql, new SQLiteParameter("@cid", cid));
        }

        //3.查询所有商品信息
        public DataTable SelectAllProductInfo(SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from ProductInfo where delFlag = 0;";
            return sQLiteHelper.FillDataTable(sql);
        }

        //4.逻辑删除类别
        public int DeleteCategory(int cid, SQLiteHelper sQLiteHelper)
        {
            string sql = "update CategoryInfo set delFlag = 1 where catid = @cid;";
            return sQLiteHelper.ExecuteNonQuery(sql, new SQLiteParameter("@cid", cid));
        }

        //5.逻辑删除商品
        public int DeleteProductInfo(int cid, SQLiteHelper sQLiteHelper)
        {
            string sql = "update ProductInfo set delFlag = 1 where catid = @cid;";
            return sQLiteHelper.ExecuteNonQuery(sql, new SQLiteParameter("@cid", cid));
        }

        //6.添加类别
        public int InsertCategory(CategoryInfo categoryInfo, SQLiteHelper sQLiteHelper)
        {
            string sql = "insert into CategoryInfo(catname, remark, delflag, subtime) " +
                "values(@cname, @remark, 0, @stime);";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@cname", categoryInfo.CatName),
                new SQLiteParameter("@remark", categoryInfo.Remark),
                new SQLiteParameter("@stime", categoryInfo.SubTime)
            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }

        //7.修改类别
        public int UpdateCategory(CategoryInfo categoryInfo, SQLiteHelper sQLiteHelper)
        {
            string sql = "update CategoryInfo set catname = @cname, remark = @remark, subtime = @stime where catid = @cid;";

            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@cid", categoryInfo.CatId),
                new SQLiteParameter("@cname", categoryInfo.CatName),
                new SQLiteParameter("@remark", categoryInfo.Remark),
                new SQLiteParameter("@stime", categoryInfo.SubTime)
            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }

        //8.商品名模糊搜索
        public DataTable SelectByPnameLike(string pname, SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from ProductInfo where proname like @pname and delFlag = 0;";
            return sQLiteHelper.FillDataTable(sql, new SQLiteParameter("@pname", "%" + pname + "%"));
        }

        //9.根据商品id查询
        public DataTable SelectByPid(int pid, SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from ProductInfo where delFlag = 0 and ProId = @pid;";
            return sQLiteHelper.FillDataTable(sql, new SQLiteParameter("@pid", pid));
        }

        //10.根据拼音模糊查询
        public DataTable SelectBySpellLike(string spell, SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from ProductInfo where ProSpell like @spell and delFlag = 0;";
            return sQLiteHelper.FillDataTable(sql, new SQLiteParameter("@spell", "%" + spell + "%"));
        }
    }
}

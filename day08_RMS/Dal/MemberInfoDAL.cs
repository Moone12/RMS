using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class MemberInfoDAL
    {
        //1.查询当前页数据
        public DataTable SelectByPage(int pageNum, int pageSize, SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from MemberInfo where removeFlag = 0 limit @start, @size;";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@start", (pageNum - 1) * pageSize),
                new SQLiteParameter("@size", pageSize),
            };
            return sQLiteHelper.FillDataTable(sql, sQLiteParameters);
        }

        //2.查询总页数
        public int SelectTotalPageCount(int pageSize, SQLiteHelper sQLiteHelper)
        {
            string sql = "select ceiling(count(*)*1.0/@size) from MemberInfo where removeFlag = 0;";
            return Convert.ToInt32(sQLiteHelper.ExecuteScalar(sql, new SQLiteParameter("@size", pageSize)));
        }

        //3.查询会员等级
        public DataTable SelectMemberType(SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from MemberType;";
            return sQLiteHelper.FillDataTable(sql);
        }

        //4.添加会员
        public int Insert(MemberInfo memberInfo, SQLiteHelper sQLiteHelper)
        {
            string sql = "INSERT INTO MemberInfo ( mname, gender, type, discount, money, points, birthday, phoneNum, registDate, endDate) " +
                "VALUES ( @mname, @gender, @type, @discount, @money, @points, @birthday, @phoneNum, @registDate, @endDate);";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@mname", memberInfo.Mname),
                new SQLiteParameter("@gender", memberInfo.Gender),
                new SQLiteParameter("@type", memberInfo.Type),
                new SQLiteParameter("@discount", memberInfo.Discount),
                new SQLiteParameter("@money", memberInfo.Money),
                new SQLiteParameter("@points", memberInfo.Points),
                new SQLiteParameter("@birthday", memberInfo.Birthday),
                new SQLiteParameter("@phoneNum", memberInfo.PhoneNum),
                new SQLiteParameter("@registDate", memberInfo.RegistDate),
                new SQLiteParameter("@endDate", memberInfo.EndDate)
            };

            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }

        //5.修改会员
        public int Update(MemberInfo memberInfo, SQLiteHelper sQLiteHelper)
        {
            string sql = "UPDATE MemberInfo SET mname = @mname,     gender = @gender,     type = @type,     discount = @discount,     money = @money,     points = @points,     birthday = @birthday,     phoneNum = @phoneNum,     registDate = @registDate,     endDate = @endDate WHERE mid = @mid;";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@mid", memberInfo.Mid),
                new SQLiteParameter("@mname", memberInfo.Mname),
                new SQLiteParameter("@gender", memberInfo.Gender),
                new SQLiteParameter("@type", memberInfo.Type),
                new SQLiteParameter("@discount", memberInfo.Discount),
                new SQLiteParameter("@money", memberInfo.Money),
                new SQLiteParameter("@points", memberInfo.Points),
                new SQLiteParameter("@birthday", memberInfo.Birthday),
                new SQLiteParameter("@phoneNum", memberInfo.PhoneNum),
                new SQLiteParameter("@registDate", memberInfo.RegistDate),
                new SQLiteParameter("@endDate", memberInfo.EndDate)
            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }

        //6.删除会员（逻辑删除，修改状态）
        public int Delete(int mid, SQLiteHelper sQLiteHelper)
        {
            string sql = "update MemberInfo set removeFlag = 1 where mid = @mid;";
            return sQLiteHelper.ExecuteNonQuery(sql, new SQLiteParameter("@mid", mid));
        }

        //7.查询所有
        public DataTable SelectAll(SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from MemberInfo where removeFlag = 0;";
            return sQLiteHelper.FillDataTable(sql);
        }

        //8.根据id查询
        public DataTable SelectByMid(int mid, SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from MemberInfo where removeFlag = 0 and mid = @mid;";
            return sQLiteHelper.FillDataTable(sql, new SQLiteParameter("@mid", mid));
        }

        //9.根据名字模糊查
        public DataTable SelectByMname(string mname, SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from MemberInfo where removeFlag = 0 and mname like @mname;";
            return sQLiteHelper.FillDataTable(sql, new SQLiteParameter("@mname", "%"+mname+"%"));
        }

        //7.查询被逻辑删除的
        public DataTable SelectRemove(SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from MemberInfo where removeFlag = 1;";
            return sQLiteHelper.FillDataTable(sql);
        }

        //8.根据尾号查询会员
        public DataTable SelectByPhoneNum(string phoneNum, SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from MemberInfo where phoneNum like @pnum;";
            return sQLiteHelper.FillDataTable(sql, new SQLiteParameter("@pnum", "_______" + phoneNum));
        }

        //9.修改会员信息
        public int UpdateMemberInfo(int mid, int money, SQLiteHelper sQLiteHelper)
        {
            string sql = "update MemberInfo set money = money - @money, points = points + @money where mid = @mid";
            return sQLiteHelper.ExecuteNonQuery(sql, new SQLiteParameter("@money", money), new SQLiteParameter("@mid", mid));
        }
    }
}

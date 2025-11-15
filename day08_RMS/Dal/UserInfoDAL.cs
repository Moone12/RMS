using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL //负责数据库操作
{
    public class UserInfoDAL
    {
        public UserInfo SelectByUnameAndPwd(string username, string password, SQLiteHelper sQLiteHelper)
        {
            UserInfo userInfo = null;
            string sql = "select * from UserInfo where username = @uname and password = @pwd;";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@uname", username),
                new SQLiteParameter("@pwd", password)
            };
            using (SQLiteDataReader sQLiteDataReader = sQLiteHelper.ExecuteReader(sql, sQLiteParameters))
            {
                if (sQLiteDataReader.Read())
                {
                    userInfo = new UserInfo()
                    {
                        Uid = sQLiteDataReader.GetInt32(0),
                        Username = sQLiteDataReader.GetString(1),
                        Password = sQLiteDataReader.GetString(2),
                        Realname = sQLiteDataReader.GetString(3),
                        Position = sQLiteDataReader.GetString(4),
                    };
                }
            }
            return userInfo;
        }

        public DataTable SelectAll(SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from UserInfo;";
            return sQLiteHelper.FillDataTable(sql);
        }

        public int Insert(UserInfo userInfo, SQLiteHelper sQLiteHelper)
        {
            string sql = "insert into UserInfo(username, password, realname, position) values(@uname, @pwd, @rname, @pos)";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@uname", userInfo.Username),
                new SQLiteParameter("@pwd", userInfo.Password),
                new SQLiteParameter("@rname", userInfo.Realname),
                new SQLiteParameter("@pos", userInfo.Position),
            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }

        public int Update(UserInfo userInfo, SQLiteHelper sQLiteHelper)
        {
            string sql = "update UserInfo set username = @uname, password = @pwd, realname = @rname, position = @pos where uid = @uid ;";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@uid", userInfo.Uid),
                new SQLiteParameter("@uname", userInfo.Username),
                new SQLiteParameter("@pwd", userInfo.Password),
                new SQLiteParameter("@rname", userInfo.Realname),
                new SQLiteParameter("@pos", userInfo.Position),
            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }

        public int Delete(int uid, SQLiteHelper sQLiteHelper)
        {
            string sql = "delete from UserInfo where uid = @uid ;";
            return sQLiteHelper.ExecuteNonQuery(sql, new SQLiteParameter("@uid", uid));
        }
    }
}

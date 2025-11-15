using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class DeskInfoDAL
    {
        //1.查询包房中的餐桌
        public DataTable SelectByRoomId(int rid, SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from DeskInfo where delflag = 0 and roomid = @rid;";
            return sQLiteHelper.FillDataTable(sql, new SQLiteParameter("@rid", rid));
        }

        //2.修改餐桌状态
        public int UpdateState(int did, int state, SQLiteHelper sQLiteHelper)
        {
            string sql = "update DeskInfo set deskState = @state where DeskId = @did";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@state", state),
                new SQLiteParameter("@did", did)
            };
            return sQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters);
        }
    }
}

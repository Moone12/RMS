using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class RoomInfoDAL
    {
        public DataTable SelectAll(SQLiteHelper sQLiteHelper)
        {
            string sql = "select * from roomInfo where delflag = 0;";
            return sQLiteHelper.FillDataTable(sql);
        }
    }
}

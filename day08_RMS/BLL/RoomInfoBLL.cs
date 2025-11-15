using Dal;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class RoomInfoBLL
    {
        public DataTable QueryAll()
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            RoomInfoDAL roomInfoDAL = new RoomInfoDAL();
            DataTable dataTable = roomInfoDAL.SelectAll(sQLiteHelper);
            sQLiteHelper.Close();
            return dataTable;
        }
    }
}

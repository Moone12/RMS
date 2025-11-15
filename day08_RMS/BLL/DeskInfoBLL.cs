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
    public class DeskInfoBLL
    {
        public DataTable QueryDeskInfo(int rid)
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            DeskInfoDAL deskInfoDAL = new DeskInfoDAL();
            DataTable dataTable = deskInfoDAL.SelectByRoomId(rid, sQLiteHelper);
            sQLiteHelper.Close();
            return dataTable;
        }
    }
}

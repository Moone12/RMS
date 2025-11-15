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
    public class ProductInfoBLL
    {
        public DataTable QueryAllCategory()
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            ProductInfoDAL productInfoDAL = new ProductInfoDAL();
            DataTable dataTable = productInfoDAL.SelectAllCategory(sQLiteHelper);
            sQLiteHelper.Close();

            return dataTable;
        }

        public DataTable QueryByCid(int cid)
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            ProductInfoDAL productInfoDAL = new ProductInfoDAL();
            DataTable dataTable = productInfoDAL.SelectByCid(cid, sQLiteHelper);
            sQLiteHelper.Close();
            return dataTable;
        }

        public DataTable QueryAllProductInfo()
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            ProductInfoDAL productInfoDAL = new ProductInfoDAL();
            DataTable dataTable = productInfoDAL.SelectAllProductInfo(sQLiteHelper);
            sQLiteHelper.Close();
            return dataTable;
        }

        public int UpdateCategory(CategoryInfo categoryInfo, int mark)
        {
            int i = 0;
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            sQLiteHelper.BeginTransaction();
            ProductInfoDAL productInfoDAL = new ProductInfoDAL();
            try
            {
                switch (mark)
                {
                    case 1: //添加
                        i = productInfoDAL.InsertCategory(categoryInfo, sQLiteHelper);
                        break;
                    case 2: //修改
                        i = productInfoDAL.UpdateCategory(categoryInfo, sQLiteHelper);
                        break;
                    case 3: //删除
                        i += productInfoDAL.DeleteCategory(categoryInfo.CatId, sQLiteHelper);
                        i += productInfoDAL.DeleteProductInfo(categoryInfo.CatId, sQLiteHelper);
                        break;

                }
                sQLiteHelper.Commit();
            }
            catch
            {
                sQLiteHelper.Rollback();
            }
            return i;
        }

        public DataTable QueryByPname(string pname)
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            ProductInfoDAL productInfoDAL = new ProductInfoDAL();
            DataTable dataTable = productInfoDAL.SelectByPnameLike(pname, sQLiteHelper);
            sQLiteHelper.Close();
            return dataTable;
        }

        public DataTable QueryBySpellOrId(string content)
        {
            DataTable dataTable = null;
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            ProductInfoDAL productInfoDAL = new ProductInfoDAL();
            if (int.TryParse(content, out int pid))
            {
                dataTable = productInfoDAL.SelectByPid(pid, sQLiteHelper);
            }
            else
            {
                dataTable = productInfoDAL.SelectBySpellLike(content, sQLiteHelper);
            }
            sQLiteHelper.Close();
            return dataTable;
        }
    }
}

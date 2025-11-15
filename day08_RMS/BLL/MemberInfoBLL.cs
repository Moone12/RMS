using Dal;
using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class MemberInfoBLL
    {
        public MemberInfoDTO QueryByPage(int pageNum, int pageSize)
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            DataTable dataTable = memberInfoDAL.SelectByPage(pageNum, pageSize, sQLiteHelper);
            int totalPageCount = memberInfoDAL.SelectTotalPageCount(pageSize, sQLiteHelper);
            sQLiteHelper.Close();

            return new MemberInfoDTO()
            {
                DataTable = dataTable,
                TotalPageCount = totalPageCount
            };
        }

        public DataTable QueryMemberType()
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            DataTable dataTable = memberInfoDAL.SelectMemberType(sQLiteHelper);
            sQLiteHelper.Close();
            return dataTable;
        }

        public int AddMemberInfo(MemberInfo memberInfo)
        {
            int i = 0;
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            sQLiteHelper.BeginTransaction();
            try
            {
                i = memberInfoDAL.Insert(memberInfo, sQLiteHelper);
                sQLiteHelper.Commit();
            }
            catch
            {
                sQLiteHelper.Rollback();
            }
            return i;
        }

        public int UpdateMemberInfo(MemberInfo memberInfo)
        {
            int i = 0;
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            sQLiteHelper.BeginTransaction();
            try
            {
                i = memberInfoDAL.Update(memberInfo, sQLiteHelper);
                sQLiteHelper.Commit();
            }
            catch
            {
                sQLiteHelper.Rollback();
            }
            return i;
        }

        public int RemoveMemberInfo(int mid)
        {
            int i = 0;
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            sQLiteHelper.BeginTransaction();
            try
            {
                i = memberInfoDAL.Delete(mid, sQLiteHelper);
                sQLiteHelper.Commit();
            }
            catch
            {
                sQLiteHelper.Rollback();
            }
            return i;
        }

        public DataTable QueryBySearch(string content)
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            sQLiteHelper.Close();
            //content ：1.编号。 2.姓名(模糊差)。3.空的
            if (string.IsNullOrEmpty(content))
            {
                return memberInfoDAL.SelectAll(sQLiteHelper);
            }
            else
            {
                if (int.TryParse(content, out int mid))
                {
                    return memberInfoDAL.SelectByMid(mid, sQLiteHelper);
                }
                else
                {
                    return memberInfoDAL.SelectByMname(content, sQLiteHelper);
                }
            }
        }

        public DataTable QueryByRemove()
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            sQLiteHelper.Close();
            return memberInfoDAL.SelectRemove(sQLiteHelper);
        }

        public DataTable QueryByPhoneNum(string phoneNum)
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            sQLiteHelper.Close();
            return memberInfoDAL.SelectByPhoneNum(phoneNum ,sQLiteHelper);
        }
    }
}

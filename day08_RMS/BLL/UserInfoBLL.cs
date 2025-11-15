using Common;
using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BLL //业务逻辑处理
{
    public class UserInfoBLL
    {
        public int LoginToUserInfoSystem(string username, string password)
        {
            string newPwd = MD5Helper.Compute(password);

            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            UserInfoDAL userInfoDAL = new UserInfoDAL();
            UserInfo userInfo = userInfoDAL.SelectByUnameAndPwd(username, newPwd, sQLiteHelper);
            sQLiteHelper.Close();

            if (userInfo == null) //用户名密码有误
            {
                return 1;
            }
            else //用户名密码正确
            {
                if (userInfo.Position == "经理")
                {
                    return 0;
                }
                else
                {
                    return 2; //非经理账号
                }
            }
        }

        public DataTable QueryAllUserInfo()
        {
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            UserInfoDAL userInfoDAL = new UserInfoDAL();
            DataTable dataTable = userInfoDAL.SelectAll(sQLiteHelper);
            sQLiteHelper.Close();
            return dataTable;
        }

        public int AddUserInfo(UserInfo userInfo)
        {
            string oldPwd = userInfo.Password;
            string newPwd = MD5Helper.Compute(oldPwd);
            userInfo.Password = newPwd;
            int i = 0;
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            sQLiteHelper.BeginTransaction();
            UserInfoDAL userInfoDAl = new UserInfoDAL();
            try
            {
                i = userInfoDAl.Insert(userInfo, sQLiteHelper);
                sQLiteHelper.Commit();
            }
            catch
            {
                sQLiteHelper.Rollback();
            }
            return i;
        }

        public int ModifyUserInfo(UserInfo userInfo)
        {
            string oldPwd = userInfo.Password;
            string newPwd = MD5Helper.Compute(oldPwd);
            userInfo.Password = newPwd;
            int i = 0;
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            sQLiteHelper.BeginTransaction();
            UserInfoDAL userInfoDAl = new UserInfoDAL();
            try
            {
                i = userInfoDAl.Update(userInfo, sQLiteHelper);
                sQLiteHelper.Commit();
            }
            catch
            {
                sQLiteHelper.Rollback();
            }
            return i;
        }

        public int RemoveUserInfo(int uid)
        {
            int i = 0;
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            sQLiteHelper.BeginTransaction();
            UserInfoDAL userInfoDAl = new UserInfoDAL();
            try
            {
                i = userInfoDAl.Delete(uid, sQLiteHelper);
                sQLiteHelper.Commit();
            }
            catch
            {
                sQLiteHelper.Rollback();
            }
            return i;
        }

        public int LoginToCateringSystem(string username, string password, string code)
        {
            //1.判断验证码
            if (code.ToUpper() != CodeHelper.realCode.ToUpper())
            {
                return 1; //验证码有误
            }

            //2.登录
            SQLiteHelper sQLiteHelper = new SQLiteHelper();
            UserInfoDAL userInfoDAL = new UserInfoDAL();
            UserInfo userInfo = userInfoDAL.SelectByUnameAndPwd(username, MD5Helper.Compute(password), sQLiteHelper);
            sQLiteHelper.Close();
            if (userInfo == null)
            {
                return 2;
            }
            return 0;
        }
    }
}

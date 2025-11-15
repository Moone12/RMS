using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class MD5Helper
    {
        public static string Compute(string password)
        {
            //1.创建MD5（1.不可逆加密算法。2.用于文件完成性校验、密码加密）
            MD5 mD5 = MD5.Create();
            //2.加密（使用hash加密算法完成加密。 任意长度内容加密后得到固定长度结果）
            byte[] bytes = mD5.ComputeHash(Encoding.UTF8.GetBytes(password));
            //3.为了方便管理使用，将加密后的结果转换为十六进制的字符串
            StringBuilder sb = new StringBuilder();
            foreach (byte item in bytes)
            {
                sb.Append(item.ToString("X2"));
            }
            return sb.ToString();
        }
    }
}

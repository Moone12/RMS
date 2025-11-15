using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CategoryInfo : EventArgs
    {
        public int CatId { get; set; }
        public string CatName { get; set; }
        public string Remark { get; set; }
        public int DelFlag { get; set; }
        public DateTime SubTime { get; set; }
    }
}

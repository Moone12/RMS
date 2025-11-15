using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class OrderInfoDTO : EventArgs
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public int RoomMinConsumption { get; set; }
        public int DeskId { get; set; }
        public string DeskName { get; set; }
        public int OrderId { get; set; }
        public int Money { get; set; }
    }
}

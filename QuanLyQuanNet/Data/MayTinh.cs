using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanNet.Data
{
    public class MayTinh
    {
        public int ID { get; set; }
        public string TenMay { get; set; }
        public string MaMay { get; set; }

        public bool TrangThai { get; set; } // true = đang dùng

        // giá theo giờ

        public int KhuVucID { get; set; }
        public virtual KhuVuc KhuVuc { get; set; }

        public virtual ICollection<PhienChoi> PhienChoi { get; set; } = new List<PhienChoi>();
    }
}

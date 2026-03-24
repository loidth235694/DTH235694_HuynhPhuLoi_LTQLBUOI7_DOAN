using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanNet.Data
{
    public class KhuVuc
    {
        public int ID { get; set; }
        public string TenKhuVuc { get; set; }

        public virtual ICollection<MayTinh> MayTinh { get; set; } = new List<MayTinh>();
    }
}

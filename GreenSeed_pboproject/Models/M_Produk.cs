using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenSeed_pboproject.Models {
    public class M_Produk {
        public string id_produk { get; set; }
        public string nama_produk { get; set; }
        public int harga_produk { get; set; }
        public int stok_produk { get; set; }
        public byte[] foto_produk { get; set; }
    }
}

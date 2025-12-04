using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenSeed_pboproject.Models {
    public class M_Transaksi {
        public int IdTransaksi { get; set; }
        public DateTime WaktuTransaksi { get; set; }
        public int AkunId { get; set; }
        public int TotalHargaProduk { get; set; }

        public List<DetailTransaksi> DetailTransaksiList { get; set; }

    }
    public class DetailTransaksi {
        public int IdDetailTransaksi { get; set; }
        public int IdProduk { get; set; }
        public int JumlahProduk { get; set; }
        public int HargaProduk { get; set; }
        public string NamaProduk { get; set; }

        public int TotalHargaProduk { get; set; }
    }
    public class ItemKeranjang {
        public int IdProduk { get; set; }
        public string NamaProduk { get; set; }
        public int HargaProduk { get; set; }
        public byte[] FotoProduk { get; set; }
        public int Qty { get; set; }


    }
}

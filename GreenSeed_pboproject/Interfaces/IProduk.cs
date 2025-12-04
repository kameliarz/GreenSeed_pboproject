using GreenSeed_pboproject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenSeed_pboproject.Interfaces {
    public interface IProduk 
    {
        List<M_Produk> GetAllProduct();
        void CreateProduct(M_Produk model);
        void UpdateProduct(M_Produk model, int id);
        void DeleteProduct(int id);
    }
}

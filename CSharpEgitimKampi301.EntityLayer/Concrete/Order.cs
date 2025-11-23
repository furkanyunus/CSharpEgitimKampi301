using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi301.EntityLayer.Concrete
{
    public class Order
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }//hangi ürünü satıtıgını bilmemiz lazım
        public virtual Product Product { get; set; }    
        //order class ında product ın ıd sini tuttunca product classndada order listesi oluşturmamız gerkiyor ki ilişki kurulabilsin
        //çünkü bir ürün birden fazla siparişe konu olabilir
        public int Quantity { get; set; }//kaç adet satıgını gösteren
        public decimal UnitPrice { get; set; }//birim fiyat bir tane ürünün fiyatı
        public int TotalPrice { get; set; }//toplam fiyat
        public int CustomerId { get; set; }//hangi müşteriye satıldıgını bilmemiz lazım
        public virtual Customer Customer { get; set; }
    }
}

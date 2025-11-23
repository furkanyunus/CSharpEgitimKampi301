using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi301.EntityLayer.Concrete
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int ProductStock { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductDescription { get; set; }
        public int CategoryId { get; set; }//her ürünün bir kategori ıd si olacak iliski kurduk
        public virtual Category Category { get; set; }////bir ürünün kategori bilgisine ulasmak için  ilişki kurduk
        //context.product.category.categoryname  product tablosunda yer alan category tablosundaki categoryname e ulasabiliriz
        //ÜRÜN Tablosu üzerinden kategori tablosuna gidebilmek için category propertysini ekledik
        //catagory sınıfındada prroduct listesi oluşturmamız gerekiyor
        //çünkü bir kategorinin birden fazla ürünü olabilir
        //bir tarafa tekil diğer tarafa çok ilişkisi kurduk
        public List<Order> Orders { get; set; }
    }
}

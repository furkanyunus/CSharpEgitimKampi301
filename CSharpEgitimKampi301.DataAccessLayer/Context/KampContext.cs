using CSharpEgitimKampi301.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi301.DataAccessLayer.Context
{/*
  DB CONTEXT SINIFI OLUŞTURULDU
    Entity Framework kullanarak veritabanı işlemlerini gerçekleştirmek için DbContext sınıfını kullanırız.
    DbContext, veritabanı bağlantısını yönetir, veritabanı tablolarını temsil eden DbSet koleksiyonlarını içerir ve veritabanı işlemlerini gerçekleştirir.
    ENTİTy katmanında yer alan tablalrı verdik
    veritabanına yansıcak olan bütün sınıfları burada DbSet olarak tanımlıcaz(ürün,katagori,müşteri,sipariş),(Product,Category,Customer,Order)
  
  */
    public class KampContext: DbContext
    {

        public DbSet<Category> Categories { get; set; }//Category olarak yazdıgımız c#daki sınıfın adı , Categories ise veri tabanında olusturulacak tablonun adı
        //yalın hali c# olsun çoğul hali veri tabanı tablosu olsun diye çoğul yaptık
        public DbSet<Product> Products { get; set; }//product tablosu ve category tablosu vs kullanmamı sağlayan şey referans eklememiz
        public DbSet<Order> Orders { get; set; }
        public DbSet<Customer> Customers { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_KararYapılari
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region If else karar yapısı
            // 1) if ve else karar yapısında süslü parantez kullanılır, ayrıca bu karar yapılarında noktalı virgül konmaz.
            // 2) C# da = Operatörü matematikte ki gibi eşitlik değil atama yapılan operatördür.
            // 3) C# da eşitlik operatörü == şeklinde gösterilir

            //string password;
            //Console.Write("Şifre girişi :");
            //password = Console.ReadLine();
            //if (password == "adana01")
            //{
            //    Console.WriteLine("Şifre doğrulandı");

            //}
            //else
            //{
            //    Console.WriteLine("Hatalı giriş");
            //}
            //Console.Read();

            //Sistemde Öğrenci kayıt arama

            //  string ad_soyad, bolum, sinif;

            //  Console.Write("Öğrencinin Ad Soyadı : ");
            //  ad_soyad=Console.ReadLine();

            //  Console.Write("Öğrencinin Bölümü : ");
            //  bolum = Console.ReadLine();

            //  Console.Write("Öğrencinin Sınıfı : ");
            //sinif = Console.ReadLine();

            //  if(ad_soyad=="ayşe demir" | ad_soyad=="efe beyaz" ||ad_soyad=="namık karaman" & bolum=="bilgisayar" & sinif == "1")
            //  {
            //      Console.WriteLine("Öğrenci doğrulandı");
            //  }
            //  else
            //  {
            //      Console.WriteLine("Öğrenci bulunamadı");
            //  }
            //  Console.Read();

            //İnt da if ve else yapısı
            //int x;
            //Console.Write("Sayıyı girin : ");
            //x=Convert.ToInt32(Console.ReadLine());
            //if (x == 2)
            //{
            //    Console.WriteLine("Sayı doğru");

            //}
            //else {
            //    Console.WriteLine("Sayı hatalı");


            //}

            //Sınav ortalaması hesaplama ve harf notu
            //int sinav1, sinav2;
            //double sonuc;
            //Console.Write("Vize puanı : ");
            //sinav1=Convert.ToInt32(Console.ReadLine());
            //Console.Write("Final puanı : ");
            //sinav2=Convert.ToInt32(Console.ReadLine());
            //sonuc=0.4*(sinav1)+0.6*(sinav2);
            //Console.WriteLine("Vize-Final ortalaması : " + sonuc);
            //if (sonuc < 50)
            //{
            //    Console.WriteLine("DD");
            //}
            //if(sonuc>=50 & sonuc <70)
            //{
            //    Console.WriteLine("CC");
            //}
            //if(sonuc >=70 & sonuc < 85)
            //{
            //    Console.WriteLine("BB");
            //}
            //if (sonuc >= 85)
            //{
            //    Console.WriteLine("AA");
            //}
            //Console.ReadKey();


            //Mod işlemleri = Bölümden kalanı bulur % ile gösterilir

            //int x = 17;
            //int sonuc = x % 5;
            //Console.WriteLine(sonuc);
            //Console.Read();
            //int sayi1,sayi2;
            //Console.Write("1.sayıyı gir : ");
            //sayi1=Convert.ToInt32(Console.ReadLine());
            //Console.Write("2.sayıyı gir : ");
            //sayi2= Convert.ToInt32(Console.ReadLine());
            //int sonuc = sayi1 % sayi2;
            //Console.WriteLine("Sonuç : " + sonuc);
            //Console.ReadKey();



            // int sayi;
            //Console.Write("sayıyı gir : ");
            //sayi = Convert.ToInt32(Console.ReadLine());

            //if (sayi %2== 0)
            //{
            //    Console.WriteLine("Sayı çifttir");
            //}
            //else
            //{
            //    Console.WriteLine("Sayı tektir");
            //}
            //Console.ReadKey();



            //ÖRNEK UYGULAMA
            //Console.WriteLine("***** Takımlar *****");
            //Console.WriteLine();
            //Console.WriteLine("1-Galatasaray");
            //Console.WriteLine("2-Fenerbahçe");
            //Console.WriteLine("3-Beşiktaş");
            //Console.WriteLine();
            //string takimsec;
            //Console.Write("Takım seç : ");
            //takimsec = Console.ReadLine();
            //if(takimsec == "1")
            //{
            //    Console.WriteLine("Galatasaray Son 5 maçı ");
            //    Console.WriteLine();
            //    Console.WriteLine("Galatasaray 1-0  Aston Villa");
            //    Console.WriteLine("Galatasaray 2-1 Samsunspor");
            //    Console.WriteLine("Galatasaray 4-3 Amed FK");
            //    Console.WriteLine("Galatasaray 2-0 Stuttgart");
            //    Console.WriteLine("Galatasaray 2-1 Fenerbahçe ");
            //}
            //if (takimsec == "2") {
            //    Console.WriteLine("Fenerbahçe 1-0 Shaktar Donetsk");
            //    Console.WriteLine("Kocaelispor 2-2 Fenerbahçe");
            //    Console.WriteLine("Çorum FK 0-5 Fenerbahçe ");
            //    Console.WriteLine("Fenerbahçe 1-2 Göztepe ");
            //    Console.WriteLine("Galatasaray 2-1 Fenerbahçe ");




            //}
            //if (takimsec == "3") {
            //    Console.WriteLine("Beşiktaş 2-1 Hapoel");
            //    Console.WriteLine("Konyaspor 2-4 Beşiktaş");
            //    Console.WriteLine("Beşiktaş 3-0 Gençlerbirliği ");
            //    Console.WriteLine("Celtic 3-2 Beşiktaş");
            //    Console.WriteLine("Kasımpaşa 2-2 Beşiktaş ");



            //}
            //Console.Read();
            //int yemepuan;
            //Console.Write("Yemeğe 5 üzerinden puan ver:");
            //yemepuan=Convert.ToInt32(Console.ReadLine());
            //switch (yemepuan) {



            //    case 1: Console.WriteLine("*1* puan"); break;
            //    case 2: Console.WriteLine("**2** puan "); break;
            //       case 3: Console.WriteLine("***3*** puan "); break;
            //        case 4: Console.WriteLine("****4**** puan"); break;
            //        case 5: Console.WriteLine("*****5***** puan "); break;
            //    default: Console.WriteLine("Hatalı Puanlandırma "); break;



            //}
            //Console.ReadKey();

            





        }











    }
}

#endregion
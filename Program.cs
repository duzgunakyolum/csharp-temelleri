using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double değişken
            //Şimdi ise double değişkenine bakalım
            //int değişkeninden farklı olarak double değişkenleri ondalıklı sayılar ile de çalışır
            //double x, y, z;
            //x = 2.3; y = 1.8; z = 0.2;
            //Console.WriteLine(x + y * z);

            // Örnek- Market alışverişi yapalım
            //double domates_kg, muz_kg, kıyma_kg;
            //domates_kg=45.10 ; muz_kg = 120.17; kıyma_kg = 450.08;
            //Console.WriteLine(" Domatesin kilosu = " + domates_kg + "TL");
            //Console.WriteLine("Muzun Kilosu = " + muz_kg + "TL");
            //Console.WriteLine("Kıymanın kilosu = "+ kıyma_kg+ "TL");

            //double domates_gr, muz_gr,kıyma_gr;
            //domates_gr = 0.450;     muz_gr = 0.600; kıyma_gr = 0.500;
            //double domates_fiyat = domates_kg * domates_gr;
            //double muz_fiyat=muz_kg * muz_gr;
            //double kıyma_fiyat = kıyma_kg * kıyma_gr;
            //double toplam_fiyat = domates_fiyat + muz_fiyat + kıyma_fiyat;
            //Console.WriteLine();
            //Console.WriteLine("******");
            //Console.WriteLine("Domates fiyat :" + "" + domates_fiyat +""+ "TL");
            //Console.WriteLine("Muz Fiyat :" + "" + muz_fiyat + "" + "TL");
            //Console.WriteLine("Kıyma Fiyat :" + "" + kıyma_fiyat + "" + "TL");
            //Console.WriteLine("*****");
            //Console.WriteLine();

            //Console.WriteLine("*****TOPLAM TUTAR*****");
            //Console.WriteLine();
            //Console.WriteLine("Toplam Fiyat : " + toplam_fiyat + "" + "TL");
            //Console.WriteLine();
            //Console.WriteLine("*****TOPLAM TUTAR*****");
            #endregion

            #region Char değişken

            //  char değişkenlerde çift tırnak yerine tek tırnak kullanılır.
            //char x, y;
            //x = 'G';
            //y = 'S';


            //Console.WriteLine(x);
            //Console.WriteLine(x + ""+ y);




            #endregion

            #region Klavye üzerinden string değer girme

            //Yine Öğrenci kartı yapalım
            //Console.WriteLine("Öğrenci Bilgisi");
            //Console.WriteLine();
            //string name, surname, age, clas, city;

            //Console.Write("Öğrenci Adı : " + "");
            //name=Console.ReadLine();

            //Console.Write("Öğrenci Soyadı : " + "");
            //surname = Console.ReadLine();

            //Console.Write("Öğrencinin Yaşı  : " + "");
            //age = Console.ReadLine();

            //Console.Write("Sınıfı  : " + "");
            //clas = Console.ReadLine();

            //Console.Write("Doğum yeri : " + "");
            //city = Console.ReadLine();
            //Console.WriteLine();
            //Console.WriteLine("Öğrenci : " + name + " " + surname);
            //Console.WriteLine("Yaş : " + age);
            //Console.WriteLine("Sınıfı : " + clas);
            //Console.WriteLine("Doğum Yeri : " + city);





            #endregion

            #region Klavye üzerinden int değer girme 

            //Online Alışveriş yapalım
            //int phoneprice, shoesprice, tvprice;
            //phoneprice = 25000;
            //shoesprice = 4500;
            //tvprice = 30000;
            //int phonecount, shoescount,tvcount;

            //Console.Write("Sepetteki X model Telefon adeti : ");
            //phonecount =int.Parse(Console.ReadLine());

            //Console.Write("Sepetteki Z model ayakkabı adeti : ");
            //shoescount =int.Parse(Console.ReadLine());

            //Console.Write("Sepetteki Z model Televizyon adeti : ");
            //tvcount = int.Parse(Console.ReadLine());

            //int totalprice = phoneprice * phonecount + shoesprice * shoescount + tvprice * tvcount;
            //Console.WriteLine("Toplam Tutar : "+ totalprice +""+"TL");



            #endregion

            #region Klavye üzerinden double değer girme
            //Şimdi ise Öğrencinin matematik dersindeki notu hesaplayalım
            //Console.Write("1.sınav notu : ");
            //double sınav1 = double.Parse(Console.ReadLine());
            //Console.Write("2.sınav notu : ");
            //double sınav2 = double.Parse(Console.ReadLine());
            //Console.Write("3.sınav notu : ");
            //double sınav3 = double.Parse(Console.ReadLine());
            //double sonuc = (sınav1 + sınav2 + sınav3) / 3;
            //Console.WriteLine("Ortalama : "+ sonuc);
            //Console.Read();



            #endregion






           
            

        }
    }
}

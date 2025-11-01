using OpenCvSharp;

namespace OpenCV
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== OpenCV C# Örnekleri ===\n");
            Console.WriteLine("1. Basit Örnek");
            Console.WriteLine("2. Kamera Örneği");
            Console.WriteLine("3. Görüntü İşleme Örnekleri");
            Console.WriteLine("0. Çıkış\n");
            Console.Write("Seçiminiz: ");

            string? secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    BasitOrnekCalistir();
                    break;
                case "2":
                    KameraOrnekCalistir();
                    break;
                case "3":
                    GoruntuIslemeCalistir();
                    break;
                case "0":
                    Console.WriteLine("Çıkılıyor...");
                    break;
                default:
                    Console.WriteLine("Geçersiz seçim!");
                    break;
            }
        }

        static void BasitOrnekCalistir()
        {
            Console.WriteLine("\n=== OpenCV Basit Örnekler ===\n");

            // Siyah bir görüntü oluştur (640x480, renkli)
            Mat image = new Mat(480, 640, MatType.CV_8UC3, Scalar.All(0));

            // Ortasına beyaz bir dikdörtgen çiz
            Cv2.Rectangle(image, new Point(200, 150), new Point(440, 330),
                         new Scalar(255, 255, 255), -1);

            // Ortasına yazı ekle
            Cv2.PutText(image, "Merhaba OpenCV!", new Point(220, 250),
                       HersheyFonts.HersheySimplex, 1, new Scalar(0, 0, 0), 2);

            // Görüntüyü göster
            Cv2.ImShow("OpenCV Ornek", image);
            Console.WriteLine("Görüntüyü görmek için bir tuşa basın...");
            Cv2.WaitKey(0);
            Cv2.DestroyAllWindows();

            Console.WriteLine("Tamamlandı!");
        }

        static void KameraOrnekCalistir()
        {
            Console.WriteLine("\nKamera örneği başlatılıyor...");
            Console.WriteLine("Çıkmak için 'q' tuşuna basın\n");

            // Kamera bağlantısı (0 = varsayılan kamera)
            using VideoCapture capture = new VideoCapture(0);

            if (!capture.IsOpened())
            {
                Console.WriteLine("Hata: Kameraya erişilemedi!");
                return;
            }

            Mat frame = new Mat();
            Mat gray = new Mat();
            Mat combined = new Mat();

            while (true)
            {
                // Kameradan frame okuma
                if (!capture.Read(frame))
                {
                    Console.WriteLine("Hata: Frame okunamadı!");
                    break;
                }

                // Görüntüyü gri tonlamaya çevir
                Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);

                // Gri görüntüyü 3 kanallı yap (birleştirme için)
                Mat gray3Channel = new Mat();
                Cv2.CvtColor(gray, gray3Channel, ColorConversionCodes.GRAY2BGR);

                // Orijinal ve gri tonlamalı görüntüleri yan yana birleştir
                Cv2.HConcat(new[] { frame, gray3Channel }, combined);

                // Görüntüyü göster
                Cv2.ImShow("Kamera - Orijinal | Gri Tonlama", combined);

                // 'q' tuşuna basılırsa çık
                if (Cv2.WaitKey(1) == 'q')
                    break;
            }

            capture.Release();
            Cv2.DestroyAllWindows();
            Console.WriteLine("Kamera kapatıldı.");
        }

        static void GoruntuIslemeCalistir()
        {
            Console.WriteLine("\n=== Görüntü İşleme Örnekleri ===\n");

            // Örnek görüntü oluştur (640x480, renkli)
            Mat image = new Mat(480, 640, MatType.CV_8UC3, new Scalar(255, 0, 0)); // Mavi arka plan

            // Çeşitli şekiller çiz
            // Yeşil daire
            Cv2.Circle(image, new Point(160, 240), 80, new Scalar(0, 255, 0), -1);

            // Kırmızı dikdörtgen
            Cv2.Rectangle(image, new Point(320, 160), new Point(480, 320),
                         new Scalar(0, 0, 255), -1);

            // Sarı çizgi
            Cv2.Line(image, new Point(100, 100), new Point(540, 380),
                    new Scalar(0, 255, 255), 5);

            // Beyaz yazı
            Cv2.PutText(image, "OpenCV Ornekleri", new Point(180, 50),
                       HersheyFonts.HersheySimplex, 1.5, new Scalar(255, 255, 255), 3);

            // Görüntü işleme işlemleri
            Console.WriteLine("1. Orijinal görüntü gösteriliyor...");
            Cv2.ImShow("Orijinal Görüntü", image);
            Cv2.WaitKey(2000); // 2 saniye bekle

            // Gri tonlamaya çevir
            Mat gray = new Mat();
            Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
            Console.WriteLine("2. Gri tonlama görüntü gösteriliyor...");
            Cv2.ImShow("Gri Tonlama", gray);
            Cv2.WaitKey(2000);

            // Blur (bulanıklaştırma) uygula
            Mat blurred = new Mat();
            Cv2.GaussianBlur(image, blurred, new Size(15, 15), 0);
            Console.WriteLine("3. Bulanıklaştırılmış görüntü gösteriliyor...");
            Cv2.ImShow("Bulanik (Blur)", blurred);
            Cv2.WaitKey(2000);

            // Kenar tespiti (Canny)
            Mat edges = new Mat();
            Cv2.Canny(gray, edges, 50, 150);
            Console.WriteLine("4. Kenar tespiti gösteriliyor...");
            Cv2.ImShow("Kenar Tespiti (Canny)", edges);
            Cv2.WaitKey(2000);

            Cv2.DestroyAllWindows();
            Console.WriteLine("\nTüm örnekler tamamlandı!");
        }
    }
}


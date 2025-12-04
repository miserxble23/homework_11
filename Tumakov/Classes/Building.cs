using System;

namespace Tumakov.Classes
{
    public class Building
    {
        // Закрытые поля
        private int zdanieId;
        private double vysota;
        private int etazhnost;
        private int kolichestvoKvartir;
        private int kolichestvoPodyezdov;
        // Статическое поле для генерации уникального номера
        private static int posledniyId = 0;

        // Свойства вместо методов
        public int Id
        {
            get { return zdanieId; }
        }
        public double Vysota
        {
            get { return vysota; }
            set
            {
                if (value >= 0)
                    vysota = value;
            }
        }
        public int Etazhnost
        {
            get { return etazhnost; }
            set
            {
                if (value >= 0)
                    etazhnost = value;
            }
        }
        public int KolichestvoKvartir
        {
            get { return kolichestvoKvartir; }
            set
            {
                if (value >= 0)
                    kolichestvoKvartir = value;
            }
        }
        public int KolichestvoPodyezdov
        {
            get { return kolichestvoPodyezdov; }
            set
            {
                if (value >= 0)
                    kolichestvoPodyezdov = value;
            }
        }
        // Конструктор по умолчанию
        public Building()
        {
            this.zdanieId = GenerirovatId();
            this.vysota = 0;
            this.etazhnost = 0;
            this.kolichestvoKvartir = 0;
            this.kolichestvoPodyezdov = 0;
        }
        // Конструктор с параметрами
        public Building(double vysota, int etazhnost, int kolichestvoKvartir, int kolichestvoPodyezdov)
        {
            this.zdanieId = GenerirovatId();
            this.Vysota = vysota;
            this.Etazhnost = etazhnost;
            this.KolichestvoKvartir = kolichestvoKvartir;
            this.KolichestvoPodyezdov = kolichestvoPodyezdov;
        }
        private static int GenerirovatId()
        {
            posledniyId++;
            return posledniyId;
        }
        public double VychislitVysotuEtazha()
        {
            if (etazhnost == 0) return 0;
            return Math.Round(vysota / etazhnost, 2);
        }
        public int VychislitKvartirVPodyezde()
        {
            if (kolichestvoPodyezdov == 0) return 0;
            return kolichestvoKvartir / kolichestvoPodyezdov;
        }
        public int VychislitKvartirNaEtazhe()
        {
            if (etazhnost == 0 || kolichestvoPodyezdov == 0) return 0;
            return kolichestvoKvartir / (etazhnost * kolichestvoPodyezdov);
        }
        public void PechatatInformaciyu()
        {
            Console.WriteLine($"Уникальный номер: {Id}");
            Console.WriteLine($"Высота: {Vysota} м");
            Console.WriteLine($"Этажность: {Etazhnost} этажей");
            Console.WriteLine($"Количество квартир: {KolichestvoKvartir}");
            Console.WriteLine($"Количество подъездов: {KolichestvoPodyezdov}");
            Console.WriteLine($"Высота этажа: {VychislitVysotuEtazha()} м");
            Console.WriteLine($"Квартир в подъезде: {VychislitKvartirVPodyezde()}");
            Console.WriteLine($"Квартир на этаже: {VychislitKvartirNaEtazhe()}");
        }
    }
}

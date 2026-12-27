using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using CurrencyConverter.Forms;
using CurrencyConverter.Interfaces;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    internal static class Program
    {
        // أرشيف الأسعار اليومية (كل ملف JSON يسجل بأحدث سعر) - مرتب تلقائياً بالتاريخ
        public static IRateService Rates = new RateService();

        // أسماء العملات بالعربية لعرضها في الجدول
        public static Dictionary<string, string> CurrencyNames = new Dictionary<string, string>()
        {
            {"USD", "دولار أمريكي"},
            {"ILS", "شيكل إسرائيلي"},
            {"JOD", "دينار أردني"},
            {"EGP", "جنيه مصري"},
            {"SAR", "ريال سعودي"},
            {"AED", "درهم إماراتي"},
            {"KWD", "دينار كويتي"},
            {"QAR", "ريال قطري"},
            {"BHD", "دينار بحريني"},
            {"OMR", "ريال عماني"},
            {"TRY", "ليرة تركية"}
        };

        // الأزواج المفضلة أثناء الجلسة فقط (من، إلى)
        public static List<Tuple<string, string>> Favorites = new List<Tuple<string, string>>();

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }

        // تحميل ملفات الأسعار من مجلد Data بجانب ملف التشغيل
        public static void LoadRates()
        {
            try
            {
                string folder = Path.Combine(Application.StartupPath, "Data");
                Rates.LoadFromFolder(folder);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه تحميل الأسعار",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // تجهيز صفوف جدول الأسعار ليوم محدد: (الرمز، الاسم، السعر)
        public static List<Tuple<string, string, decimal>> GetRateRows(string date)
        {
            List<Tuple<string, string, decimal>> rows = new List<Tuple<string, string, decimal>>();
            RateRecord record = Rates.GetByDate(date);
            if (record == null) return rows;

            foreach (KeyValuePair<string, decimal> kv in record.rates)
            {
                string name;
                bool found = CurrencyNames.TryGetValue(kv.Key, out name);
                if (!found) name = kv.Key;

                Tuple<string, string, decimal> row = new Tuple<string, string, decimal>(kv.Key, name, kv.Value);
                rows.Add(row);
            }
            return rows;
        }

        public static string GetCurrencyName(string code)
        {
            string name;
            if (CurrencyNames.TryGetValue(code, out name)) return name;
            return code;
        }

        // معادلة التحويل باستخدام decimal للدقة المالية
        public static decimal Convert(decimal amount, decimal fromRate, decimal toRate)
        {
            if (fromRate <= 0)
                throw new ArgumentException("سعر عملة المصدر يجب أن يكون أكبر من صفر.");
            if (toRate <= 0)
                throw new ArgumentException("سعر عملة الهدف يجب أن يكون أكبر من صفر.");
            if (amount < 0)
                throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً.");

            return amount * (toRate / fromRate);
        }

        // إضافة زوج للمفضلة مع منع التكرار (Tuple يقارن بالقيمة)
        public static bool AddFavorite(string from, string to)
        {
            Tuple<string, string> pair = new Tuple<string, string>(from, to);
            if (Favorites.Contains(pair)) return false;
            Favorites.Add(pair);
            return true;
        }

        public static void RemoveFavorite(string from, string to)
        {
            Favorites.Remove(new Tuple<string, string>(from, to));
        }

        public static void Logout()
        {
            Favorites.Clear();
        }
    }
}

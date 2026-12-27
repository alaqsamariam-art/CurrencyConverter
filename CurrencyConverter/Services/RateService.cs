using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using CurrencyConverter.Interfaces;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    // قراءة ملفات الأسعار والتحقق منها وتخزينها مرتبة بالتاريخ
    public class RateService : IRateService
    {
        private SortedList<string, RateRecord> archive = new SortedList<string, RateRecord>();

        public void LoadFromFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath)) return;
            ImportFiles(Directory.GetFiles(folderPath, "*.json"));
        }

        public void ImportFiles(string[] filePaths)
        {
            if (filePaths == null) return;

            foreach (string path in filePaths)
            {
                try
                {
                    RateRecord record = ReadFile(path);
                    // إذا التاريخ موجود نحدّثه وإلا نضيفه
                    if (archive.ContainsKey(record.date))
                        archive[record.date] = record;
                    else
                        archive.Add(record.date, record);
                }
                catch (Exception ex)
                {
                    throw new Exception("فشل قراءة الملف: " + Path.GetFileName(path) + "\n" + ex.Message);
                }
            }
        }

        private RateRecord ReadFile(string path)
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            RateRecord record = serializer.Deserialize<RateRecord>(File.ReadAllText(path));

            if (record == null)
                throw new Exception("ملف JSON فارغ أو غير صالح.");

            DateTime parsedDate;
            if (string.IsNullOrWhiteSpace(record.date) ||
                !DateTime.TryParseExact(record.date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                throw new Exception("صيغة التاريخ غير صحيحة (المتوقع yyyy-MM-dd).");

            if (record.rates == null || record.rates.Count == 0)
                throw new Exception("حقل rates مفقود أو فارغ.");

            if (!record.rates.ContainsKey("USD") || record.rates["USD"] != 1.0m)
                throw new Exception("العملة المرجعية USD يجب أن تكون موجودة وسعرها 1.");

            foreach (KeyValuePair<string, decimal> kv in record.rates)
            {
                if (string.IsNullOrWhiteSpace(kv.Key))
                    throw new Exception("يوجد رمز عملة فارغ.");
                if (kv.Value <= 0)
                    throw new Exception("سعر العملة " + kv.Key + " يجب أن يكون موجباً.");
            }

            return record;
        }

        public SortedList<string, RateRecord> GetArchive()
        {
            return archive;
        }

        public RateRecord GetByDate(string date)
        {
            if (date != null && archive.ContainsKey(date)) return archive[date];
            return null;
        }

        public RateRecord GetLatestRecord()
        {
            if (archive.Count == 0) return null;
            return archive.Values[archive.Count - 1];
        }

        public List<string> GetAvailableDates()
        {
            return new List<string>(archive.Keys);
        }
    }
}

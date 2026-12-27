using System;
using System.Collections.Generic;
using CurrencyConverter.Models;

namespace CurrencyConverter.Interfaces
{
    // واجهة الأرشيف: تحدد العمليات المطلوبة فقط (Abstraction / Interface)
    public interface IRateService
    {
        void LoadFromFolder(string folderPath);
        void ImportFiles(string[] filePaths);
        SortedList<string, RateRecord> GetArchive();
        RateRecord GetByDate(string date);
        RateRecord GetLatestRecord();
        List<string> GetAvailableDates();
    }
}

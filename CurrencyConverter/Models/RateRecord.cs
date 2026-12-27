using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    // يمثل ملف أسعار يوم واحد (حسب شكل JSON المطلوب في المشروع)
    public class RateRecord
    {
        public string date { get; set; }
        public string @base { get; set; }
        public Dictionary<string, decimal> rates { get; set; }
 



        public string DateValue { get { return date; } }
        public string BaseCurrency { get { return @base; } }
        public Dictionary<string, decimal> RatesDictionary { get { return rates; } }
    }
}

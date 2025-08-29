using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
namespace auction_get_txt
{
    

    public static class HtmlCleaner
    {
        public static string CleanHtml(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            string output = input;

            // حذف NoticeText: Untitled
            output = Regex.Replace(output, @"NoticeText:\s*Untitled", "", RegexOptions.IgnoreCase);

            // حذف استایل‌ها و CSS
            output = Regex.Replace(output, @"<style[\s\S]*?</style>", "", RegexOptions.IgnoreCase);

            // حذف تمام تگ‌های HTML
            output = Regex.Replace(output, @"<[^>]+>", "", RegexOptions.IgnoreCase);

            // حذف فاصله‌های اضافه و خط‌های خالی
            output = Regex.Replace(output, @"\s{2,}", " ");
            output = Regex.Replace(output, @"(\r?\n){2,}", "\n");

            return output.Trim();
        }
    }

}

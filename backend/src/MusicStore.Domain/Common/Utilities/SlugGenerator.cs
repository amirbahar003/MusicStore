using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MusicStore.Domain.Common.Utilities
{
    public static class SlugGenerator
    {
        public static string Generate(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.", nameof(title));

            // یکسان‌سازی حروف عربی و فارسی
            title = title.Replace('ي', 'ی').Replace('ك', 'ک');

            // تبدیل فاصله‌ها و علائم به خط تیره
            title = Regex.Replace(title, @"[^\p{L}\p{M}\p{N}]+", "-");

            // حذف خط تیره از ابتدا و انتها
            title = title.Trim('-');

            return title;
        }
    }
}

using Microsoft.AspNetCore.Mvc.Filters;
using PsychologicalForumManager.Infrastructure.Filters;
using System.Text;

namespace PsychologicalForumManager.Infrastructure.Filters
{
    public class SensitiveWordFilterAttribute : ActionFilterAttribute
    {
        private static SensitiveWordFilter _chineseFilter;
        private static SensitiveWordFilter _englishFilter;
        private readonly string[] _propertiesToFilter;

        static SensitiveWordFilterAttribute()
        {
            var basePath = AppDomain.CurrentDomain.BaseDirectory;

            // 加载中文敏感词
            var chineseWordsPath = Path.Combine(basePath, "Resources", "SensitiveWords", "chinese.txt");
            if (File.Exists(chineseWordsPath))
            {
                var chineseWords = File.ReadAllLines(chineseWordsPath, Encoding.UTF8)
                    .Where(line => !string.IsNullOrWhiteSpace(line) && !line.StartsWith("#"))
                    .Select(line => line.Trim())
                    .ToArray();

                _chineseFilter = new SensitiveWordFilter(chineseWords);
            }

            // 加载英文敏感词
            var englishPath = Path.Combine(basePath, "Resources", "SensitiveWords", "english.txt");
            if (File.Exists(englishPath))
            {
                var englishWords = File.ReadAllLines(englishPath, Encoding.UTF8)
                    .Where(line => !string.IsNullOrWhiteSpace(line) && !line.StartsWith("#"))
                    .Select(line => line.Trim().ToLower())
                    .ToArray();

                _englishFilter = new SensitiveWordFilter(englishWords);
            }
        }

        public SensitiveWordFilterAttribute(params string[] propertiesToFilter)
        {
            _propertiesToFilter = propertiesToFilter;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            foreach (var arg in context.ActionArguments.Values)
            {
                if (arg == null)
                    continue;

                var properties = arg.GetType().GetProperties()
                    .Where(p => _propertiesToFilter.Contains(p.Name) && p.PropertyType == typeof(string));

                foreach (var prop in properties)
                {
                    var value = prop.GetValue(arg) as string;
                    if (string.IsNullOrEmpty(value))
                        continue;

                    var filtered = value;
                    if (_chineseFilter != null)
                    {
                        filtered = _chineseFilter.Filter(filtered);
                    }

                    if (_englishFilter != null)
                    {
                        filtered = _englishFilter.Filter(filtered);
                    }

                    prop.SetValue(arg, filtered);
                }
            }

            base.OnActionExecuting(context);
        }
    }
}

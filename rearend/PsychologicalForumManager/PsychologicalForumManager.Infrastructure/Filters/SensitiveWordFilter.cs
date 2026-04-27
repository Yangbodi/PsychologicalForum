using System.Text;

namespace PsychologicalForumManager.Infrastructure.Filters
{
    public class SensitiveWordFilter
    {
        private readonly Dictionary<char, object> _sensitiveWordMap;

        public SensitiveWordFilter(string[] sensitiveWords)
        {
            _sensitiveWordMap = new Dictionary<char, object>();
            LoadSensitiveWords(sensitiveWords);
        }

        private void LoadSensitiveWords(string[] sensitiveWords)
        {
            foreach (var word in sensitiveWords)
            {
                if (string.IsNullOrEmpty(word))
                    continue;

                var currentMap = _sensitiveWordMap;
                for (int i = 0; i < word.Length; i++)
                {
                    char c = word[i];

                    if (!currentMap.ContainsKey(c))
                    {
                        // 创建新的字典并赋值
                        currentMap[c] = new Dictionary<char, object>();
                    }

                    if (i == word.Length - 1)
                    {
                        // 确保转换前对象存在且类型正确
                        var nextMap = currentMap[c] as Dictionary<char, object>;
                        if (nextMap == null)
                        {
                            nextMap = new Dictionary<char, object>();
                            currentMap[c] = nextMap;
                        }
                        nextMap['*'] = null;
                    }
                    else
                    {
                        // 确保转换前对象存在且类型正确
                        var nextMap = currentMap[c] as Dictionary<char, object>;
                        if (nextMap == null)
                        {
                            nextMap = new Dictionary<char, object>();
                            currentMap[c] = nextMap;
                        }
                        currentMap = nextMap;
                    }
                }
            }
        }

        public string Filter(string text, char replacement = '*')
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // 保存原始文本,用于最后替换
            var originalText = text;

            // 将文本转换为小写并去除空格进行检查
            text = text.ToLowerInvariant();
            var processedChars = text.ToCharArray();
            var result = new char[text.Length];
            Array.Copy(processedChars, result, text.Length);

            var currentMap = _sensitiveWordMap;
            var sensitiveWordLength = 0;
            var beginIndex = 0;

            for (int i = 0; i < processedChars.Length; i++)
            {
                char c = processedChars[i];

                // 跳过空格
                if (char.IsWhiteSpace(c))
                {
                    continue;
                }

                if (currentMap.ContainsKey(c))
                {
                    if (sensitiveWordLength == 0)
                    {
                        beginIndex = i;
                    }
                    sensitiveWordLength++;

                    var nextMap = currentMap[c] as Dictionary<char, object>;
                    if (nextMap != null && nextMap.ContainsKey('*'))
                    {
                        // 找到敏感词,替换原始文本中对应位置的字符
                        var originalIndex = beginIndex;
                        var replacedCount = 0;

                        while (replacedCount < sensitiveWordLength && originalIndex < originalText.Length)
                        {
                            if (!char.IsWhiteSpace(originalText[originalIndex]))
                            {
                                result[originalIndex] = replacement;
                                replacedCount++;
                            }
                            originalIndex++;
                        }
                    }

                    currentMap = nextMap ?? _sensitiveWordMap;
                }
                else
                {
                    i = i - sensitiveWordLength;
                    sensitiveWordLength = 0;
                    currentMap = _sensitiveWordMap;
                }
            }

            return new string(result);
        }

        // 添加一个辅助方法来处理常见的变形
        private string NormalizeText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // 1. 转换为小写
            text = text.ToLowerInvariant();

            // 2. 去除重复字符 (例如: fxxxx -> fx)
            var chars = text.ToCharArray();
            var lastChar = chars[0];
            var sb = new StringBuilder();
            sb.Append(lastChar);

            for (int i = 1; i < chars.Length; i++)
            {
                if (chars[i] != lastChar)
                {
                    sb.Append(chars[i]);
                    lastChar = chars[i];
                }
            }

            // 3. 去除空格
            return sb.ToString().Replace(" ", "");
        }
    }
}

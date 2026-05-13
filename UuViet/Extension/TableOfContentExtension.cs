using HtmlAgilityPack;
using System.Text.RegularExpressions;

namespace UuViet.Extension
{
    public class TocItem
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public string Tag { get; set; } // h2, h3
    }

    public static class TocHelper
    {
        public static (string content, List<TocItem> toc) Generate(string html)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var toc = new List<TocItem>();
            var nodes = doc.DocumentNode.SelectNodes("//h2 | //h3");

            if (nodes == null) return (html, toc);

            int index = 0;

            foreach (var node in nodes)
            {
                var text = node.InnerText.Trim();

                // tạo id sạch
                var id = GenerateSlug(text);
                if (string.IsNullOrEmpty(id))
                    id = "section-" + index++;

                node.SetAttributeValue("id", id);

                toc.Add(new TocItem
                {
                    Id = id,
                    Text = text,
                    Tag = node.Name.ToLower()
                });
            }

            return (doc.DocumentNode.InnerHtml, toc);
        }

        private static string GenerateSlug(string text)
        {
            text = text.ToLower();
            text = RemoveVietnameseAccents(text);
            text = Regex.Replace(text, @"[^a-z0-9\s-]", "");
            text = Regex.Replace(text, @"\s+", "-");
            return text;
        }

        private static string RemoveVietnameseAccents(string text)
        {
            string[] arr1 = new string[] { "á","à","ả","ã","ạ","ă","ắ","ằ","ẳ","ẵ","ặ","â","ấ","ầ","ẩ","ẫ","ậ",
                                      "đ",
                                      "é","è","ẻ","ẽ","ẹ","ê","ế","ề","ể","ễ","ệ",
                                      "í","ì","ỉ","ĩ","ị",
                                      "ó","ò","ỏ","õ","ọ","ô","ố","ồ","ổ","ỗ","ộ","ơ","ớ","ờ","ở","ỡ","ợ",
                                      "ú","ù","ủ","ũ","ụ","ư","ứ","ừ","ử","ữ","ự",
                                      "ý","ỳ","ỷ","ỹ","ỵ"};
            string[] arr2 = new string[] { "a","a","a","a","a","a","a","a","a","a","a","a","a","a","a","a","a",
                                      "d",
                                      "e","e","e","e","e","e","e","e","e","e","e",
                                      "i","i","i","i","i",
                                      "o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o",
                                      "u","u","u","u","u","u","u","u","u","u","u",
                                      "y","y","y","y","y"};

            for (int i = 0; i < arr1.Length; i++)
            {
                text = text.Replace(arr1[i], arr2[i]);
            }
            return text;
        }
    }
}

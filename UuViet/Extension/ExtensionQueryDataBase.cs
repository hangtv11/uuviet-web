using UuViet.Entity.Postgres;

namespace UuViet.Extension
{
    public static class ExtensionQueryDataBase
    {
        public static List<Categories> GetScholarshipTree(List<Categories> allCategories, string rootId)
        {
            var result = new List<Categories>();

            void Traverse(string id)
            {
                var node = allCategories.FirstOrDefault(c => c.Id == id);
                if (node != null && !result.Contains(node))
                {
                    result.Add(node);

                    var children = allCategories.Where(c => c.Root == id).ToList();
                    foreach (var child in children)
                    {
                        Traverse(child.Id);
                    }
                }
            }

            Traverse(rootId);
            return result;
        }
    }
}

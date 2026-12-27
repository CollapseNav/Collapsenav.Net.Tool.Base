namespace Collapsenav.Net.Tool.Region;

public static partial class Region
{
    /// <summary>
    /// 在已初始化的省份中按名称包含查询，按省、市、区县、街道的顺序返回至多 take 条结果。
    /// </summary>
    public static IEnumerable<RegionTreeNode> GetRegionsByName(string name, int take = 10)
        => SearchNames(AllTreeProvinces, name, take);

    /// <summary>
    /// 只查询当前区划的下级。名称为空时列出直接下级。
    /// </summary>
    public static IEnumerable<RegionTreeNode> GetRegionsByName(this RegionTreeNode region, string name, int take = 10)
        => SearchNames(region.Child, name, take);

    private static IEnumerable<RegionTreeNode> SearchNames(IReadOnlyCollection<RegionTreeNode>? children, string name, int take)
    {
        if (children == null || take <= 0)
            yield break;

        name = name?.Trim() ?? string.Empty;
        var pending = new Queue<IReadOnlyCollection<RegionTreeNode>>();
        pending.Enqueue(children);
        while (pending.Count > 0)
        {
            foreach (var node in pending.Dequeue())
            {
                if (name.Length == 0 || node.Name?.Contains(name) == true)
                {
                    yield return node;
                    if (--take == 0)
                        yield break;
                }
                if (name.Length > 0 && node.Child != null)
                    pending.Enqueue(node.Child);
            }
        }
    }

    /// <summary>
    /// 从省级开始逐级匹配完整区划路径，如“江苏省常州市新北区”或“江苏常州新北”。
    /// 输入有剩余或存在多个匹配时返回 null。
    /// </summary>
    public static RegionTreeNode? GetRegion(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        var matches = MatchPath(AllTreeProvinces, name.Trim()).Take(2).ToList();
        return matches.Count == 1 ? matches[0] : null;
    }

    private static IEnumerable<RegionTreeNode> MatchPath(IReadOnlyCollection<RegionTreeNode>? nodes, string address)
    {
        if (nodes == null)
            yield break;

        foreach (var node in nodes)
        {
            var name = node.Name;
            if (name == null || name.Length == 0)
                continue;

            var length = MatchNameLength(name, address);
            if (length == address.Length)
                yield return node;
            else if (length > 0 || name is "市辖区" or "县" or "省直辖县级行政区划" or "自治区直辖县级行政区划")
            {
                // 直辖市、省直辖县等地址中通常省略中间的分组节点。
                foreach (var match in MatchPath(node.Child, address.Substring(length)))
                    yield return match;
            }
        }
    }

    private static readonly string[] RegionSuffixes =
    {
        "维吾尔自治区", "壮族自治区", "回族自治区", "自治区", "自治州", "自治县", "地区", "街道",
        "省", "市", "区", "县", "旗", "镇", "乡"
    };

    private static int MatchNameLength(string name, string address)
    {
        if (address.StartsWith(name, StringComparison.Ordinal))
            return name.Length;
        if (address[0] != name[0])
            return 0;

        foreach (var suffix in RegionSuffixes)
        {
            if (!name.EndsWith(suffix, StringComparison.Ordinal))
                continue;
            int length = name.Length - suffix.Length;
            // 至少保留两个字，避免用单字猜测区划。
            return length >= 2 && address.StartsWith(name.Substring(0, length), StringComparison.Ordinal) ? length : 0;
        }
        return 0;
    }
}

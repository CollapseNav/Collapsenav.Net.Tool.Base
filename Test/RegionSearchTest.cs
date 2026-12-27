using Collapsenav.Net.Tool.Region;
using Xunit;
using Regions = Collapsenav.Net.Tool.Region.Region;

namespace Collapsenav.Net.Tool.Test;

public class RegionSearchTest
{
    [Fact]
    public void NameSearchIncludesStreetsAndKeepsDuplicateNames()
    {
        var districts = Regions.GetRegionsByName("鼓楼区").Select(node => node.Code);
        Assert.Contains("320106", districts);
        Assert.Contains("320302", districts);
        var street = Assert.Single(Regions.GetRegionsByName("三井街道"));
        Assert.Equal("320411002", street.Code);
        Assert.Equal("新北区", street.Parent.Name);
    }

    [Fact]
    public void NameSearchRespectsSubtreeAndLimit()
    {
        var nanjing = Regions.GetTreeCity("3201");
        Assert.Equal("320106", Assert.Single(nanjing.GetRegionsByName("鼓楼区")).Code);
        Assert.Empty(nanjing.GetRegionsByName("新北区"));
        Assert.Equal(nanjing.Child.Take(2), nanjing.GetRegionsByName("", 2));
        Assert.Equal("320411", Assert.Single(Regions.GetRegionsByName("新北", 1)).Code);
        Assert.Empty(Regions.GetRegionsByName("街道", 0));
        Assert.Empty(Regions.GetRegionsByName("街道", -1));
    }

    [Fact]
    public void EmptyNameListsOnlyDirectChildren()
    {
        var root = Regions.GetRoot();
        Assert.Equal(root.Child, Regions.GetRegionsByName("", int.MaxValue));
        var street = Assert.Single(Regions.GetRegionsByName("三井街道"));
        Assert.Empty(street.GetRegionsByName(""));
    }

    [Theory]
    [InlineData("江苏省常州市新北区", "320411")]
    [InlineData("江苏常州新北", "320411")]
    [InlineData("江苏省常州新北区三井街道", "320411002")]
    [InlineData("江苏南京鼓楼", "320106")]
    [InlineData("江苏徐州鼓楼", "320302")]
    [InlineData("北京市东城区", "110101")]
    [InlineData("湖北仙桃", "429004")]
    [InlineData("新疆和田地区和田市", "653201")]
    [InlineData("新疆和田地区和田县", "653221")]
    public void AddressMatchesCompletePath(string address, string code)
    {
        Assert.Equal(code, Regions.GetRegion(address)?.Code);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    [InlineData("鼓楼区")]
    [InlineData("新疆和田地区和田")]
    [InlineData("江苏南京新北")]
    [InlineData("江苏常州新北不存在")]
    public void InvalidOrIncompleteAddressDoesNotGuess(string address)
    {
        Assert.Null(Regions.GetRegion(address));
    }
}

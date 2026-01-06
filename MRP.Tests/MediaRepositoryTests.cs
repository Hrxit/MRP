using Xunit;
using MRP.Repositories;

public class MediaRepositoryTests
{
    private readonly MediaRepository _repo = new();

    [Fact]
    public void Search_WithNoFilters_ReturnsResult()
    {
        var result = _repo.Search(null, null, null, null, null, null, null);
        Assert.NotNull(result);
    }

    [Fact]
    public void Search_WithTitleFilter_DoesNotThrow()
    {
        var result = _repo.Search("test", null, null, null, null, null, null);
        Assert.NotNull(result);
    }

    [Fact]
    public void Search_WithGenreFilter_DoesNotThrow()
    {
        var result = _repo.Search(null, "action", null, null, null, null, null);
        Assert.NotNull(result);
    }

    [Fact]
    public void Search_WithMediaTypeFilter_DoesNotThrow()
    {
        var result = _repo.Search(null, null, "movie", null, null, null, null);
        Assert.NotNull(result);
    }

    [Fact]
    public void Search_WithReleaseYearFilter_DoesNotThrow()
    {
        var result = _repo.Search(null, null, null, 2020, null, null, null);
        Assert.NotNull(result);
    }

    [Fact]
    public void Search_WithAgeRestrictionFilter_DoesNotThrow()
    {
        var result = _repo.Search(null, null, null, null, 16, null, null);
        Assert.NotNull(result);
    }

    [Fact]
    public void Search_WithRatingFilter_DoesNotThrow()
    {
        var result = _repo.Search(null, null, null, null, null, 4.0, null);
        Assert.NotNull(result);
    }

    [Fact]
    public void Search_WithSortByTitle_DoesNotThrow()
    {
        var result = _repo.Search(null, null, null, null, null, null, "title");
        Assert.NotNull(result);
    }

    [Fact]
    public void Search_WithSortByYear_DoesNotThrow()
    {
        var result = _repo.Search(null, null, null, null, null, null, "year");
        Assert.NotNull(result);
    }

    [Fact]
    public void Search_WithSortByRating_DoesNotThrow()
    {
        var result = _repo.Search(null, null, null, null, null, null, "rating");
        Assert.NotNull(result);
    }
}

using OnyxSimMarketScope;

public static class DomainReviewTests
{
    public static void Run()
    {
        var item = new DomainReview(49, 34, 11, 89);
        if (DomainReviewLens.Score(item) != 188) throw new Exception("domain score mismatch");
        if (DomainReviewLens.Lane(item) != "ship") throw new Exception("domain lane mismatch");
    }
}

using OnyxSimMarketScope;

public static class PolicyTests
{
    public static void Run()
    {
        var signalcase_1 = new Signal(66, 93, 9, 5, 12);
        if (Policy.Score(signalcase_1) != 226) throw new Exception("score mismatch");
        if (Policy.Classify(signalcase_1) != "accept") throw new Exception("decision mismatch");
        var signalcase_2 = new Signal(87, 107, 26, 18, 13);
        if (Policy.Score(signalcase_2) != 183) throw new Exception("score mismatch");
        if (Policy.Classify(signalcase_2) != "accept") throw new Exception("decision mismatch");
        var signalcase_3 = new Signal(67, 88, 18, 21, 10);
        if (Policy.Score(signalcase_3) != 124) throw new Exception("score mismatch");
        if (Policy.Classify(signalcase_3) != "review") throw new Exception("decision mismatch");
    }
}

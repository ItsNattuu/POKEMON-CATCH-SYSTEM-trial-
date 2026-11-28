public class CatchResult
{
    // Was the Pokemon caught?
    public bool Caught { get; set; }
    // Number of successful shake checks
    public int Shakes { get; set; }
    // The calculated 'a' value
    public double A { get; set; }
    // The calculated 'b' value
    public int B { get; set; }
    // Catch probability
    public double Probability { get; set; }
}
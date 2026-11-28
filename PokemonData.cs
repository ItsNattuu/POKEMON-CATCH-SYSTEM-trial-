public class PokemonData
{
    // BASIC POKEMON INFORMATION
    public string Name { get; set; }
    public string Species { get; set; }
    public int Level { get; set; }
    // HP
    public int MaxHP { get; set; }
    public int CurrentHP { get; set; }
    // CATCH RATE
    // Base catch rate of the Pokemon.
    // Valid range: 3 - 255
    public int BaseCatchRate { get; set; }
    // WEIGHT
    // Weight in pounds.
    // Used by Heavy Ball.
    public double WeightLbs { get; set; }
    // SPEED
    // Base Speed of the Pokemon.
    // Used by Fast Ball.
    public int BaseSpeed { get; set; }
    // TYPES
    // Used by Net Ball.
    public bool IsBugType { get; set; }
    public bool IsWaterType { get; set; }
    // PREVIOUSLY CAUGHT
    // Used by Repeat Ball.
    public bool WasCaughtBefore { get; set; }
    // GENDER
    // Examples:
    // "Male"
    // "Female"
    // "Genderless"
    public string Gender { get; set; }
    // MOON STONE EVOLUTION
    // Used by Moon Ball.
    public bool HasMoonStoneEvolution { get; set; }
}
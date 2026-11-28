public class CatchContext
{
    // BATTLE INFORMATION
    // Number of turns that have passed in the battle.
    // Used by Timer Ball and Quick Ball.
    public int Turns { get; set; }
    // Level of the player's active Pokémon.
    // Used by Level Ball.
    public int PlayerPokemonLevel { get; set; }
    // ENVIRONMENT
    // Is the battle taking place in a cave?
    // Used by Dusk Ball.
    public bool IsInCave { get; set; }
    // Is it currently night?
    // Used by Dusk Ball.
    public bool IsNight { get; set; }
    // FISHING / WATER
    // Was the Pokémon encountered while fishing?
    // Used by Lure Ball / Dive Ball.
    public bool WasFishing { get; set; }
    // Is the player currently diving?
    // Used by Dive Ball.
    public bool IsDiving { get; set; }
    // Is the player surfing?
    // Used by Dive Ball.
    public bool IsSurfing { get; set; }
    // LOVE BALL
    // The gender of the player's active Pokémon.
    public string PlayerPokemonGender { get; set; }
    // SAFARI ZONE
    // Is this encounter taking place in the Safari Zone?
    public bool IsSafariZone { get; set; }
    // Rocks thrown at the Pokémon.
    public int RocksThrown { get; set; }
    // Bait/Food used on the Pokémon.
    public int FoodUsed { get; set; }
}
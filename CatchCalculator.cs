using System;

public static class CatchCalculator
{
    public static CatchResult TryCatch(
        PokemonData pokemon,
        PokeBall ball,
        StatusCondition status,
        CatchContext context)
    {
        // 1. MASTER BALL
        if (ball == PokeBall.MasterBall)
        {
            return new CatchResult
            {
                Caught = true,
                Shakes = 4,
                A = 255,
                B = 65535,
                Probability = 1.0
            };
        }
        // 2. GET BASE CATCH RATE
        double rate = pokemon.BaseCatchRate;
        // 3. APPLY BALL EFFECT
        rate = ApplyBallEffect(rate, pokemon, ball, context);
        // Make sure catch rate stays within valid range.
        rate = Math.Clamp(rate, 1, 255);
        // 4. GET BALL MULTIPLIER
        double ballMultiplier =
            GetBallMultiplier(pokemon, ball, context);
        // 5. STATUS MULTIPLIER
        double statusMultiplier =
            GetStatusMultiplier(status);
        // 6. CALCULATE 'a'
        //
        // a =
        //
        // ((3 × MaxHP - 2 × CurrentHP)
        //  × CatchRate × BallMultiplier)/
        //          (3 × MaxHP)
        //
        // Then multiply by StatusMultiplier.
        double a =
            ((3.0 * pokemon.MaxHP -
              2.0 * pokemon.CurrentHP)
             * rate
             * ballMultiplier)
            / (3.0 * pokemon.MaxHP);

        a *= statusMultiplier;
        // 7. GUARANTEED CATCH
        if (a >= 255)
        {
            return new CatchResult
            {
                Caught = true,
                Shakes = 4,
                A = a,
                B = 65535,
                Probability = 1.0
            };
        }
        double b =
            65535.0 *
            Math.Pow(a / 255.0, 0.25);

        int bValue = (int)Math.Floor(b);
        // 9. CALCULATE CATCH PROBABILITY
        double probability =
            Math.Pow(
                (bValue + 1.0) / 65536.0,
                4
            );
        int successfulShakes = 0;
        for (int i = 0; i < 4; i++)
        {
            int randomNumber =
                Random.Shared.Next(0, 65536);

            if (randomNumber > bValue)
            {
                break;
            }
            successfulShakes++;
        }
        bool caught = successfulShakes == 4;
        return new CatchResult
        {
            Caught = caught,
            Shakes = successfulShakes,
            A = a,
            B = bValue,
            Probability = probability
        };
    }
    private static double ApplyBallEffect(
        double rate,
        PokemonData pokemon,
        PokeBall ball,
        CatchContext context)
    {
        switch (ball)
        {
            case PokeBall.HeavyBall:

                if (pokemon.WeightLbs < 451.5)
                {
                    rate -= 20;
                }
                else if (pokemon.WeightLbs >= 677.3 &&
                         pokemon.WeightLbs <= 903.0)
                {
                    rate += 30;
                }
                else if (pokemon.WeightLbs > 903.0)
                {
                    rate += 40;
                }

                break;
        }
        return rate;
    }
    private static double GetBallMultiplier(
        PokemonData pokemon,
        PokeBall ball,
        CatchContext context)
    {
        switch (ball)
        {

            // NORMAL BALLS
            case PokeBall.PokeBall:
            case PokeBall.PremierBall:
            case PokeBall.HealBall:
            case PokeBall.LuxuryBall:
                return 1.0;
            // GREAT BALL
            case PokeBall.GreatBall:
                return 1.5;
            // ULTRA BALL
            case PokeBall.UltraBall:
                return 2.0;
            // SAFARI BALL
            case PokeBall.SafariBall:
                return 1.5;
            // SPORT BALL
            case PokeBall.SportBall:
                return 1.5;
            // NET BALL
            case PokeBall.NetBall:
                if (pokemon.IsBugType ||
                    pokemon.IsWaterType)
                {
                    return 3.5;
                }
                return 1.0;
            // DIVE BALL
            case PokeBall.DiveBall:
                if (context.IsDiving ||
                    context.IsSurfing ||
                    context.WasFishing)
                {
                    return 3.5;
                }
                return 1.0;
            // DUSK BALL
            case PokeBall.DuskBall:
                if (context.IsInCave ||
                    context.IsNight)
                {
                    return 3.5;
                }

                return 1.0;
            // REPEAT BALL
            case PokeBall.RepeatBall:

                if (pokemon.WasCaughtBefore)
                {
                    return 3.0;
                }

                return 1.0;
            // QUICK BALL
            case PokeBall.QuickBall:

                if (context.Turns == 0)
                {
                    return 4.0;
                }
                return 1.0;
            // FAST BALL
            case PokeBall.FastBall:
                if (pokemon.BaseSpeed >= 100)
                {
                    return 4.0;
                }
                return 1.0;
            // NEST BALL
            case PokeBall.NestBall:
                if (pokemon.Level <= 19)
                {
                    return 3.0;
                }
                return 1.0;
            // LEVEL BALL
            case PokeBall.LevelBall:
                if (context.PlayerPokemonLevel >=
                    pokemon.Level * 4)
                {
                    return 4.0;
                }
                if (context.PlayerPokemonLevel >=
                    pokemon.Level * 2)
                {
                    return 2.0;
                }
                if (context.PlayerPokemonLevel >
                    pokemon.Level)
                {
                    return 1.5;
                }
                return 1.0;
            // TIMER BALL
            case PokeBall.TimerBall:
                if (context.Turns >= 30)
                {
                    return 4.0;
                }
                if (context.Turns >= 20)
                {
                    return 3.5;
                }
                if (context.Turns >= 10)
                {
                    return 2.0;
                }
                if (context.Turns >= 5)
                {
                    return 1.5;
                }
                return 1.0;
            // LURE BALL
            case PokeBall.LureBall:

                if (context.WasFishing)
                {
                    return 3.5;
                }
                return 1.0;
            // LOVE BALL
            case PokeBall.LoveBall:
                if (pokemon.Species == null ||
                    context.PlayerPokemonGender == null)
                {
                    return 1.0;
                }
                if (pokemon.Gender !=
                    context.PlayerPokemonGender)
                {
                    return 1.0;
                }
                return 8.0;
            // MOON BALL
            case PokeBall.MoonBall:
                if (pokemon.HasMoonStoneEvolution)
                {
                    return 4.0;
                }

                return 1.0;
            // DREAM BALL
            case PokeBall.DreamBall:
                return 255.0;
            // PARK BALL
            case PokeBall.ParkBall:
                return 255.0;
            // ----------------------------------------------------
            // HEAVY BALL
            // ----------------------------------------------------

            case PokeBall.HeavyBall:
                return 1.0;
            default:
                return 1.0;
        }
    }
    // STATUS MULTIPLIER
    private static double GetStatusMultiplier(
        StatusCondition status)
    {
        switch (status)
        {
            case StatusCondition.Sleep:
            case StatusCondition.Freeze:
                return 2.0;
            case StatusCondition.Paralysis:
            case StatusCondition.Poison:
            case StatusCondition.Burn:
                return 1.5;
            case StatusCondition.None:
            default:
                return 1.0;
        }
    }
}
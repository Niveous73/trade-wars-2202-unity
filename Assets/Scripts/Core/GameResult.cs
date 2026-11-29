using System;

namespace TradeWars2202.Core
{
    public readonly struct GameResult
    {
        public TradeError Error { get; }

        public bool Succeeded => Error == TradeError.None;

        GameResult(TradeError error)
        {
            Error = error;
        }

        public static GameResult Success => new GameResult(TradeError.None);

        public static GameResult Fail(TradeError error)
        {
            if (error == TradeError.None)
            {
                throw new ArgumentOutOfRangeException(nameof(error));
            }

            return new GameResult(error);
        }
    }
}

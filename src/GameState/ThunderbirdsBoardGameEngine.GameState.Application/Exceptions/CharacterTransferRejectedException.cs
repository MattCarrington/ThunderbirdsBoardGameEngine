using ThunderbirdsBoardGameEngine.GameState.Application.TransferCharacters;

namespace ThunderbirdsBoardGameEngine.GameState.Application.Exceptions
{
    public sealed class CharacterTransferRejectedException : Exception
    {
        public CharacterTransferRejectionReason Reason { get; }

        private CharacterTransferRejectedException(CharacterTransferRejectionReason reason)
            : base("The requested character transfer was rejected.")
        {
            Reason = reason;
        }

        private CharacterTransferRejectedException(CharacterTransferRejectionReason reason, Exception? innerException = null)
            : base("The requested character transfer was rejected.", innerException)
        {
            Reason = reason;
        }

        public static CharacterTransferRejectedException FromDecision(CharacterTransferDecision decision)
        {
            if (decision.IsPermitted)
            {
                throw new ArgumentException(
                    "A permitted decision cannot produce a rejection exception.",
                    nameof(decision));
            }

            return new(decision.RejectionReason
                ?? throw new InvalidOperationException(
                    "A rejected transfer decision must provide a reason."));
        }

        public static CharacterTransferRejectedException OutsideActiveCharacterSpace(Exception? innerException)
        {
            return new(CharacterTransferRejectionReason.OutsideActiveCharacterSpace, innerException);
        }
    }
}

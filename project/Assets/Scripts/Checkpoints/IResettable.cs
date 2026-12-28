namespace PathOfShadows
{
    /// <summary>
    /// Obiekt, który potrafi zapamiętać swój stan i do niego wrócić.
    /// Używa tego menedżer punktów kontrolnych.
    /// </summary>
    public interface IResettable
    {
        /// <summary>Zapamiętuje obecny stan.</summary>
        void SaveState();

        /// <summary>Przywraca ostatnio zapamiętany stan.</summary>
        void RestoreState();
    }
}

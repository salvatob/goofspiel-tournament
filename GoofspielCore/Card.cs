namespace GoofspielCore;

public readonly record struct Card(byte Value) {
    public static bool operator <(Card card, int num) => card.Value < num;
    public static bool operator >(Card card, int num) => card.Value > num;
    public static bool operator >=(Card card, int num) => card.Value >= num;
    public static bool operator <=(Card card, int num) => card.Value <= num;
    public static bool operator ==(Card card, int num) => card.Value == num;
    public static bool operator !=(Card card, int num) => card.Value != num;

    public static implicit operator Card(int value) => new((byte)value);

}
public abstract record Refusal
{
    public sealed record NotFound : Refusal;
    public sealed record NameTaken(string FirstName, string LastName) : Refusal;
    public sealed record DeadlinePassed : Refusal;
    public sealed record GuestNotInParty : Refusal;
    public sealed record InvalidRsvp(IReadOnlyList<string> Allowed) : Refusal;
    public sealed record BlankName : Refusal;
    public sealed record PartyChangedSinceLoaded : Refusal;
}

public readonly struct Result<T>
{
    readonly T? value;

    Result(T value) => this.value = value;
    Result(Refusal refusal) => Refusal = refusal;

    public Refusal? Refusal { get; }

    public T Value => Refusal is null ? value! : throw new InvalidOperationException($"Refused: {Refusal}");

    public static implicit operator Result<T>(T value) => new(value);
    public static implicit operator Result<T>(Refusal refusal) => new(refusal);
}

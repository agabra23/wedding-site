public static class Rsvps
{
    public const string Pending = "pending";
    public const string Attending = "attending";
    public const string Declined = "declined";
}

public static class RsvpChangedBy
{
    public const string Guest = "guest";
    public const string Admin = "admin";
}

public record GuestName(string? FirstName, string? LastName);

public record RsvpAnswer(string? GuestId, string? Rsvp);

public record Guest(
    string Id,
    string FirstName,
    string LastName,
    string FirstNameNormalized,
    string LastNameNormalized,
    string Rsvp,
    DateTime? RsvpChangedAt,
    string? RsvpChangedBy)
{
    public static Guest New(string firstName, string lastName)
    {
        var unnamedPendingGuest = new Guest(DocumentIds.New(), "", "", "", "", Rsvps.Pending, RsvpChangedAt: null, RsvpChangedBy: null);
        return unnamedPendingGuest.Renamed(firstName, lastName);
    }

    internal Guest Renamed(string firstName, string lastName)
    {
        var (trimmedFirst, trimmedLast) = (firstName.Trim(), lastName.Trim());
        return this with
        {
            FirstName = trimmedFirst,
            LastName = trimmedLast,
            FirstNameNormalized = Names.Normalize(trimmedFirst),
            LastNameNormalized = Names.Normalize(trimmedLast),
        };
    }

    internal bool HasSameNameAs(Guest other) =>
        FirstNameNormalized == other.FirstNameNormalized && LastNameNormalized == other.LastNameNormalized;

    internal Guest Answered(string rsvp, DateTime now, string by) =>
        this with { Rsvp = rsvp, RsvpChangedAt = now, RsvpChangedBy = by };
}

public record Party(string Id, List<Guest> Guests)
{
    public string Pk { get; init; } = Partitioning.SameKeyForEveryDocument;

    static readonly string[] AnswersGuestsMayGive = [Rsvps.Attending, Rsvps.Declined];
    static readonly string[] AnswersAdminsMaySet = [Rsvps.Pending, Rsvps.Attending, Rsvps.Declined];

    public static Party New(IEnumerable<Guest> guests) => new(DocumentIds.New(), guests.ToList());

    public Result<Party> AnswerAsGuest(IReadOnlyCollection<RsvpAnswer> answers, DateTime now, DateTime? deadline)
    {
        if (answers.Any(a => !AnswersGuestsMayGive.Contains(a.Rsvp)))
            return new Refusal.InvalidRsvp(AnswersGuestsMayGive);
        if (IsPastDeadline(now, deadline))
            return new Refusal.DeadlinePassed();
        if (answers.Any(a => Find(a.GuestId) is null))
            return new Refusal.GuestNotInParty();

        var latestAnswerByGuestId = answers
            .GroupBy(a => a.GuestId!)
            .ToDictionary(answersForGuest => answersForGuest.Key, answersForGuest => answersForGuest.Last().Rsvp!);

        return WithGuests(Guests.Select(guest =>
            latestAnswerByGuestId.TryGetValue(guest.Id, out var rsvp)
                ? guest.Answered(rsvp, now, RsvpChangedBy.Guest)
                : guest));
    }

    public Result<Party> SetRsvpAsAdmin(string guestId, string? rsvp, DateTime now)
    {
        if (!AnswersAdminsMaySet.Contains(rsvp))
            return new Refusal.InvalidRsvp(AnswersAdminsMaySet);
        if (Find(guestId) is not { } guest)
            return new Refusal.NotFound();
        return WithGuestReplaced(guest.Answered(rsvp!, now, RsvpChangedBy.Admin));
    }

    public Result<PartyChange> Remove(string guestId)
    {
        if (Find(guestId) is null) return new Refusal.NotFound();
        return Without(guestId);
    }

    public Result<GuestMove> Move(string guestId, Party? into)
    {
        if (Find(guestId) is not { } guest) return new Refusal.NotFound();

        var movingWithinSameParty = into?.Id == Id;
        if (movingWithinSameParty) return new GuestMove(new PartyChange.Unchanged(this), new PartyChange.Unchanged(this));

        return new GuestMove(Without(guestId), JoinPartyOrStartNewOne(into, [guest]));
    }

    internal static PartyChange JoinPartyOrStartNewOne(Party? existingParty, IReadOnlyCollection<Guest> guests) =>
        existingParty is null
            ? new PartyChange.Created(New(guests))
            : new PartyChange.Updated(existingParty.WithGuests([.. existingParty.Guests, .. guests]));

    internal Guest? Find(string? guestId) => Guests.FirstOrDefault(g => g.Id == guestId);

    internal Party WithGuestReplaced(Guest updatedGuest) =>
        WithGuests(Guests.Select(g => g.Id == updatedGuest.Id ? updatedGuest : g));

    static bool IsPastDeadline(DateTime now, DateTime? deadline) => deadline.HasValue && now > deadline.Value;

    Party WithGuests(IEnumerable<Guest> guests) => this with { Guests = guests.ToList() };

    PartyChange Without(string guestId)
    {
        var remainingGuests = Guests.Where(g => g.Id != guestId).ToList();
        var lastGuestLeft = remainingGuests.Count == 0;
        return lastGuestLeft
            ? new PartyChange.Deleted(this)
            : new PartyChange.Updated(WithGuests(remainingGuests));
    }
}

public sealed class GuestList(IEnumerable<Party> parties)
{
    readonly List<Guest> everyGuestInEveryParty = parties.SelectMany(p => p.Guests).ToList();

    public Result<PartyChange> Add(IReadOnlyCollection<GuestName> names, Party? into)
    {
        if (names.Any(n => string.IsNullOrWhiteSpace(n.FirstName) || string.IsNullOrWhiteSpace(n.LastName)))
            return new Refusal.BlankName();

        var newGuests = new List<Guest>();
        foreach (var newGuest in names.Select(n => Guest.New(n.FirstName!, n.LastName!)))
        {
            if (NameAlreadyTaken(newGuest, alsoCheckAgainst: newGuests) is { } nameTaken) return nameTaken;
            newGuests.Add(newGuest);
        }
        return Party.JoinPartyOrStartNewOne(into, newGuests);
    }

    public Result<Party> Rename(Party party, string guestId, string? newFirstName, string? newLastName)
    {
        if (party.Find(guestId) is not { } guest) return new Refusal.NotFound();
        if (IsGivenButBlank(newFirstName) || IsGivenButBlank(newLastName)) return new Refusal.BlankName();

        var renamed = guest.Renamed(
            newFirstName ?? guest.FirstName,
            newLastName ?? guest.LastName);

        if (NameAlreadyTaken(renamed) is { } nameTaken) return nameTaken;
        return party.WithGuestReplaced(renamed);
    }

    static bool IsGivenButBlank(string? namePart) => namePart is not null && string.IsNullOrWhiteSpace(namePart);

    Refusal.NameTaken? NameAlreadyTaken(Guest guest, IEnumerable<Guest>? alsoCheckAgainst = null)
    {
        var everyOtherGuest = everyGuestInEveryParty
            .Concat(alsoCheckAgainst ?? [])
            .Where(other => other.Id != guest.Id);

        return everyOtherGuest.Any(other => other.HasSameNameAs(guest))
            ? new Refusal.NameTaken(guest.FirstName, guest.LastName)
            : null;
    }
}

public abstract record PartyChange(Party Party)
{
    public sealed record Created(Party Party) : PartyChange(Party);
    public sealed record Updated(Party Party) : PartyChange(Party);
    public sealed record Deleted(Party Party) : PartyChange(Party);
    public sealed record Unchanged(Party Party) : PartyChange(Party);
}

public sealed record GuestMove(PartyChange From, PartyChange To);

static class DocumentIds
{
    public static string New() => Guid.NewGuid().ToString("N");
}

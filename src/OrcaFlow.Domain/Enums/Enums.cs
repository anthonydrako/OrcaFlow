namespace OrcaFlow.Domain.Enums;

public enum QuoteStatus
{
    Draft = 1,
    Sent = 2,
    Viewed = 3,
    Won = 4,
    Lost = 5,
    Expired = 6
}

public enum QuoteActivityType
{
    Created = 1,
    StatusChange = 2,
    ClientAction = 3,
    UserNote = 4,
    SystemEvent = 5
}

public enum UserRole
{
    Admin = 1,
    Seller = 2,
    Viewer = 3
}

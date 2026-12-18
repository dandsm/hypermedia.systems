namespace hypermedia.systems.Results;

public enum ErrorCode
{
    NotFound, //404
    Conflict, //409
    PreconditionFailed, //412
    ValidationFailed, //400 || 422
    Unknown //500
}
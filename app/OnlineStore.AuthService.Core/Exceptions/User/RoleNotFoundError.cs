namespace OnlineStore.AuthService.Core.Exceptions.User;

public class RoleNotFoundError: BaseErrorException
{
    public RoleNotFoundError(string message): base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "ROLE_NOT_FOUND";
        }
    }
}
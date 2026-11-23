namespace Application.Dto.Employee;

public static class EmployeeDto
{
    public record Response(
        long Id,
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber);
}
namespace TASK_5.Exceptions
{
    public class EmailAlreadyExistsException : Exception
    {
        public EmailAlreadyExistsException() : base("Email already exists!")
        {

        }
    }
}

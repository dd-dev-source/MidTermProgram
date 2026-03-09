namespace MidTermPractical.CustomException
{
    public class DuplicateStudentException : Exception
    {
        public DuplicateStudentException(string msg) : base(msg)
        {
            
        }
    }
}

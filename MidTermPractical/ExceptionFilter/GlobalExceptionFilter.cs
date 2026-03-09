using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MidTermPractical.CustomException;

namespace MidTermPractical.ExceptionFilter
{
    public class GlobalExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            int statuscode = 500;
            string errormsg = "Internal Server Error";

            if(context.Exception is StudentNotFoundException)
            {
                statuscode = 404;
                errormsg = "OnException methods executes - SNFE";
            }

            if(context.Exception is InvalidAgeException)
            {
                statuscode = 404;
                errormsg = "OnException methods executes - IAE";
            }

            if (context.Exception is DuplicateStudentException)
            {
                statuscode = 404;
                errormsg = "OnException methods executes - DSE";
            }

            var res = new 
            {
                StatusCode = statuscode,
                ErrorMsg = errormsg,
                Msg = context.Exception.Message
            };

            context.Result = new ObjectResult(res)
            {
                StatusCode = statuscode
            };

            context.ExceptionHandled = true;
                
        }

    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TMP.Communication.Responses.Errors;
using TMP.Exception.ExceptiosBase;
using TMP.Exception.Resources;

namespace TMP.Api.FIlter;

public class ExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is TaskManagerProException)
        {
            HandleProjectException(context);
        }
        else
        {
            ThrowUnkowError(context);
        }
    }

    private void HandleProjectException(ExceptionContext context)
    {
        var taskManagerProException = (TaskManagerProException)context.Exception;
        var errorResponse = new ResponseError(taskManagerProException.GetErrors());

        context.HttpContext.Response.StatusCode = taskManagerProException.StatusCode;
        context.Result = new ObjectResult(errorResponse);
    }

    private void ThrowUnkowError(ExceptionContext context)
    {
        var errorResponse = new ResponseError(ResourceErrorUser.UNKNOW_ERROR);

        context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Result = new ObjectResult(errorResponse);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RestfulApi.Filters
{
    public class ValidateShirtEmptyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            ShirtRequestDto? shirtRequest = context.ActionArguments["shirtRequest"] as ShirtRequestDto;
            if(shirtRequest == null)
            {
                context.ModelState.AddModelError("ShirtRequest","The shirt can't be null");
                context.Result = new BadRequestObjectResult(context.ModelState);
            }
        }
        
    }
}
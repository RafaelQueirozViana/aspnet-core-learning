using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RestfulApi.Filters
{
    public class ValidateShirtIdAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            var shirtId = context.ActionArguments["id"] as int?;

            if (shirtId.HasValue)
            {
                if (shirtId <= 0)
                {
                    context.ModelState.AddModelError("ShirtId", "The ShirtId can't be less than 1");
                    context.Result = new BadRequestObjectResult(context.ModelState);
                }
                
               else if(!ShirtsRepository.ShirtExists(shirtId.Value))
                {
                    context.ModelState.AddModelError("ShirtId", "The shirt doesn't exist");
                    context.Result = new NotFoundObjectResult(context.ModelState);
                }
            }


        }
    }
}
using BuildingBlocks.Shared.Core;

namespace Application.UseCases
{
    public abstract class BaseHandler<TRequest, TResult>
    {
        protected async Task<OutputResult<TResult>> HandleWithErrorHandlingAsync(
            TRequest request,
            Func<TRequest, Task<OutputResult<TResult>>> action)
        {
            try
            {
                return await action(request);
            }

            catch (AppException ex)
            {
                var errorMessage = ex.SourceLayer switch
                {
                    "Api" => ex.Message,
                    "Domain" => ex.Message,
                    "Application" => ex.Message,
                    "Infrastructure" or "Persistence" => "A system error occurred",
                    _ => "Unexpected error occurred"
                };

                return OutputResult<TResult>.Fail(errorMessage, ex.ErrorCode);
            }

            catch (Exception)
            {
                return OutputResult<TResult>.Fail("An unexpected error occurred");
            }
        }
    }
}
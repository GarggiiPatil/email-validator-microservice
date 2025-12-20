// using EmailValidator.Models;
// using EmailValidator.Services;

// namespace EmailValidator.Handlers
// {
//     public class EmailValidationHandler
//     {
//         private readonly EmailValidationService _service;

//         public EmailValidationHandler(EmailValidationService service)
//         {
//             _service = service;
//         }

//         public async Task<EmailValidationResponse> HandleAsync(EmailRequest request)
//         {
//             return await _service.ValidateAsync(request.Email);
//         }
//     }
// }

using EmailValidator.Models;
using EmailValidator.Services;

namespace EmailValidator.Handlers
{
    public class EmailValidationHandler
    {
        private readonly EmailValidationService _service = new();

        public EmailValidationResponse Handle(EmailRequest request)
        {
            return _service.ValidateAsync(request.Email).Result;
        }
    }
}

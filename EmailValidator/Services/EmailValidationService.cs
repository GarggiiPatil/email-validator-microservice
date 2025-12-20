// using System.Text.RegularExpressions;
// using DnsClient;
// using System.Net.Http;
// using System.Text.Json;

// namespace EmailValidator.Services
// {
//     public class EmailValidationService
//     {
//         private static readonly Regex EmailRegex =
//             new(@"^(?!\.)(?!.*\.\.)([A-Za-z0-9._%+-]+)@([A-Za-z0-9.-]+\.[A-Za-z]{2,})$",
//                 RegexOptions.Compiled);

//         private readonly LookupClient _dnsClient = new();
//         private readonly HttpClient _httpClient = new();

//         public bool IsFormatValid(string email)
//         {
//             return EmailRegex.IsMatch(email);
//         }

//         public async Task<bool> DomainExistsAsync(string domain)
//         {
//             try
//             {
//                 var result = await _dnsClient.QueryAsync(domain, QueryType.MX);
//                 return result.Answers.MxRecords().Any();
//             }
//             catch
//             {
//                 return false;
//             }
//         }

//         public async Task<bool> IsDeliverableAsync(string email)
//         {
//             try
//             {
//                 var response = await _httpClient.GetAsync($"https://emailrep.io/{email}");
//                 if (!response.IsSuccessStatusCode) return false;

//                 var json = await response.Content.ReadAsStringAsync();
//                 using var doc = JsonDocument.Parse(json);

//                 if (doc.RootElement.TryGetProperty("reputation", out var rep))
//                 {
//                     return rep.GetString() != "bad";
//                 }

//                 return true;
//             }
//             catch
//             {
//                 return false;
//             }
//         }
//     }
// }


using System.Text.RegularExpressions;
using DnsClient;
using EmailValidator.Models;

namespace EmailValidator.Services
{
    public class EmailValidationService
    {
        private static readonly Regex EmailRegex =
            new(@"^(?!\.)(?!.*\.\.)([A-Za-z0-9._%+-]+)@([A-Za-z0-9.-]+\.[A-Za-z]{2,})$");

        private readonly LookupClient _dnsClient = new();

        public async Task<EmailValidationResponse> ValidateAsync(string email)
        {
            var response = new EmailValidationResponse
            {
                Email = email,
                IsValid = true
            };

            if (string.IsNullOrWhiteSpace(email))
            {
                response.IsValid = false;
                response.Issues.Add("Email is empty");
                return response;
            }

            if (!EmailRegex.IsMatch(email))
            {
                response.IsValid = false;
                response.Issues.Add("Invalid email format");
                return response;
            }

            var domain = email.Split('@')[1];
            response.Domain = domain;

            try
            {
                var dnsResult = await _dnsClient.QueryAsync(domain, QueryType.MX);
                response.IsDeliverable = dnsResult.Answers.Count > 0;
            }
            catch
            {
                response.IsDeliverable = false;
                response.Issues.Add("Domain lookup failed");
            }

            return response;
        }
    }
}

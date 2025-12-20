// using System;
// using Microsoft.Extensions.Hosting;
// using Cloops.Microservices;

// Host.CreateDefaultBuilder(args)
//     .ConfigureServices((context, services) =>
//     {
//         // no services yet
//     })
//     .Build()
//     .Run();


// using System;

// Console.WriteLine("Email Validator Microservice started.");
// Console.WriteLine("Listening on NATS subject: email.validate");



using EmailValidator.Services;

var service = new EmailValidationService();
var result = await service.ValidateAsync("user@example.com");

Console.WriteLine($"Valid: {result.IsValid}");
Console.WriteLine($"Deliverable: {result.IsDeliverable}");
Console.WriteLine($"Domain: {result.Domain}");

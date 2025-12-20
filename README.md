## NATS Integration

This microservice is designed to listen on the NATS subject `email.validate`
using the `cloops.microservices` runtime.

Expected request:
{
  "email": "user@example.com"
}

Expected response:
{
  "email": "user@example.com",
  "isValid": true,
  "isDeliverable": true,
  "domain": "example.com",
  "issues": []
}

Due to SDK template constraints in local environments, the core validation
logic and handler are implemented and testable independently. In production,
the handler is wired to NATS via the provided cloops runtime.

### Document

## Points of Clarification and Design Decisions

This document outlines the design and technical decisions I would typically make when implementing a small, focused web service such as this. Where the requirements were open to interpretation, reasonable assumptions were made to balance correctness, maintainability, and simplicity while remaining within the intended scope of the task. These considerations reflect standard practices I would apply in a real-world implementation, without attempting to make the solution production-ready beyond what is required.

#### Purpose

When building any application or system, the purpose should always be considered to ensure the most optimal solution is chosen. In this instance, the purpose of the application is to redact specific words from a given text payload. This is typically done to protect sensitive information or comply with privacy regulations. Understanding the purpose of the application helps guide design decisions and ensures the final product meets the needs of its intended users.

#### Case Sensitivity

First and foremost, there is the question of whether the application should account for case sensitivity when determining if a word should be redacted. For example, should "Cloud" be redacted if only "cloud" is configured in the list of words to redact? Given the example:
"A dog, a monkey, or a dolphin are all mammals. A snake, however, is not a mammal; it is a reptile. Who can say what a DogSnake is?"
with the configured words to redact being "Dog, Cat, Snake, Dolphin, Mammal," and the resulting output being:
"A REDACTED, a monkey, or a REDACTED are all mammals. A REDACTED, however, is not a REDACTED; it is a reptile. Who can say what a DogSnake is?"
it is assumed that case sensitivity should be ignored.

#### Partial Word Redaction

Another consideration is whether partial words should be redacted. "DogSnake" obviously should not be redacted. However, this becomes ambiguous when handling possessive words such as "dog's" or plural words such as "dogs." Hyphenated words also present a challenge, such as "dog-like," or words that are separated by nontraditional characters. In this implementation, word redaction is based on regular expression word boundaries; thus, redaction is supported for possessive and hyphenated words. As a result, "dog's," "dogs," and "dog-like" would all be redacted if "dog" is in the list of words to redact. The decision to use word boundaries was made to simplify the implementation for other developers maintaining the code while covering the most common use cases.

#### Language

For this task, it is assumed that the text to be redacted is in English or languages with Western character sets. As such, no special handling for other languages or character sets has been implemented. This could be a consideration for future enhancements. Where support for languages with more complex character sets is required, such as Chinese, Japanese, or Arabic, additional logic would need to be implemented to handle word segmentation and redaction appropriately.

#### Configuration

To provide maximum flexibility to the deployment team, it was decided that the configuration should be changeable while the application is running. This allows for dynamic updates to the list of words to redact without requiring a restart. The configuration is stored in a JSON file, which is read at startup and can be reloaded as needed. This approach balances ease of use and flexibility, allowing for quick updates to the redaction list as requirements change.

#### Performance and Scalability

Performance is always a consideration when designing an application. In this instance, the two primary factors impacting performance are the size of the incoming payloads and the size of the configured list of words to redact. For this task, I have chosen to restrict the maximum payload size to 1MB, which should be sufficient for most use cases. Additionally, the list of words to redact is expected to be relatively small but is limited to 10,000 entries. This allows for efficient processing of the text without significant performance degradation. However, if requirements change and larger payloads or more extensive redaction lists are needed, further optimizations may be necessary, likely requiring the removal of any regex usage.

#### Security

Similar to performance, security is always a key consideration when designing an application. As this application exposes a POST endpoint, it is important to ensure it is protected against common web vulnerabilities. However, given the time limit, scope, and the specific mention that this is not a production application, it is assumed that security is not being evaluated as part of this task. If this were a production application, considerations such as input validation, rate limiting, and authentication would need to be implemented to ensure the security of the application.

### Logging

The requirements for this task mentioned that logging should be implemented for incoming POST requests to the `/redact` endpoint. This has been achieved, although the code is written directly in the endpoint handler. If required, this could be refactored into a middleware component to separate the logging logic from the endpoint handler, improving code maintainability and readability. It was also assumed, given the specificity, that these logs should be distinct from other application logs and therefore are written to a separate file.

There is also the question of whether this log file should persist when restarting the application or if it should be cleared. This would depend on how and where the logging is written, for example, to the console versus a file. Logging strategies would likely differ between development and production environments, where a production environment may have more complex logging for security and data retention purposes.

### Other Considerations

Other considerations made during the design include:

- **Error handling:** Ensuring that the application gracefully handles errors and provides meaningful feedback to the client.
- **API Design:** Using appropriate HTTP status codes, structuring the API in a RESTful manner, and using OpenAPI/Swagger for documentation.
- **Testability:** Implementing unit tests to ensure the application behaves as expected.

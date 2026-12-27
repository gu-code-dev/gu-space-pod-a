## Issue #2 - Dockerfile and Docker Compose

**Contributor:** Vidhi Srivastava
**Date:** 26 December 2026
**AI tool:** ChatGPT

### Prompt summary

Requested assistance with implementing a multi-stage
.NET 10 API Dockerfile, completing Docker Compose,
configuring persistent volumes and health checks,
protecting environment variables, and verifying the
Issue #2 acceptance criteria.

### AI output

- Multi-stage Dockerfile guidance.
- Docker Compose configuration suggestions.
- Environment variable and Docker ignore guidance.
- Troubleshooting and verification commands.

### Implementation and verification

- Configured build and runtime stages with non-root execution.
- Configured persistent volumes and infrastructure health checks.
- Documented environment variables using sample values.
- Excluded local secrets and unnecessary build files.
- Verified the infrastructure and API container locally.
- Verified existing .NET and Angular tests, formatting,
  linting and Angular production build.
- Removed unintended Angular analytics configuration changes.

All verification commands were executed locally.
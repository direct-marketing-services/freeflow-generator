# Security Audit Response

This document records the response to the security audit provided at `https://dms-security-audit-report.vercel.app/security-audit-report-pl`.

## Honest scope statement

**Overall risk remains HIGH due to unresolved findings in the out-of-scope `SkarbnicaNarodowa` codebase.** This repository (`freeflow-generator`) resolves all findings that apply to the FreeFlowGenerator code path. Cross-repo findings (IDs 2, 3, 4, 6, 8, 9, 10) are tracked in a separate issue and will be remediated in the SkarbnicaNarodowa modernization plan.

---

## Part 1 — Remediated in this repo

### #1 Critical — Hardcoded SQL `sa` password
- **Issue**: [#10](https://github.com/direct-marketing-services/freeflow-generator/issues/10)
- **Finding**: Password for the SQL `sa` account was stored in plain text in `FreeFlowGeneratorSE/FreeFlowGeneratorSK/App.config` and `Settings.settings`.
- **Resolution**: Legacy configuration files are not copied into this repo. `ConnectionStrings:DmsDb` is stored in ASP.NET Core user-secrets. `docs/SECRETS.md` documents the required key. No `Password=` strings exist in committed source.
- **Verification**: `grep -rEn 'Password=' src/ tests/ appsettings.json` returns zero matches.

### #5 High — Command injection through `lpr.exe`
- **Issue**: [#11](https://github.com/direct-marketing-services/freeflow-generator/issues/11)
- **Finding**: `XeroxPrinter.cs` / `XeroxPrinter2.cs` interpolated file paths into `lpr.exe` arguments without quoting.
- **Resolution**: The shell-out is eliminated entirely. `DMS.Printing` implements a native C# LPR client over TCP (RFC 1179). `PrintRequestValidator` rejects file paths outside the configured `Printing:OutputDirectory`.
- **Verification**: `grep -rEni 'Process\.Start|lpr\.exe|ProcessStartInfo|System\.Diagnostics\.Process' src/DMS.Printing/` returns zero matches.

### #7 Medium — Verbose logging disclosing exception internals
- **Issue**: [#12](https://github.com/direct-marketing-services/freeflow-generator/issues/12)
- **Finding**: Logs and message boxes contained full exception details (`ex.ToString()`, `exception.Demystify()`).
- **Resolution**: Serilog is configured with default level `Information` and `Microsoft.AspNetCore` override `Warning`. A `SensitiveDataDestructuringPolicy` redacts `Password`, `SenderEmailPassword`, and `ConnectionString` properties from any logged object.
- **Verification**: Unit tests assert that logged objects containing these properties render `[REDACTED]`.

### #11 Medium — TLS certificate validation disabled
- **Issue**: [#13](https://github.com/direct-marketing-services/freeflow-generator/issues/13)
- **Finding**: SQL connection strings used `TrustServerCertificate=True`.
- **Resolution**: `ConnectionStringSecurityValidator` parses every connection string at startup and throws `InvalidOperationException` if `TrustServerCertificate=True` is present in `ConnectionStrings:DmsDb`. It also rejects inline `Password=` / `Pwd=` values.
- **Verification**: Unit tests cover allowed, rejected, and TrustServerCertificate cases.

### #12 Medium — .NET Framework 4.5 end-of-life
- **Issue**: [#14](https://github.com/direct-marketing-services/freeflow-generator/issues/14)
- **Finding**: Legacy `FreeFlowGeneratorSE.csproj` targeted .NET Framework 4.5, which is no longer supported.
- **Resolution**: All projects in `freeflow-generator` target `net8.0` via `Directory.Build.props` or explicit project settings.
- **Verification**: `find . -name "*.csproj" -exec grep -l 'v4.5' {} \;` returns zero matches.

### #14 Low — Network paths and internal IPs in configuration
- **Issue**: [#15](https://github.com/direct-marketing-services/freeflow-generator/issues/15)
- **Finding**: `App.config` / `Settings.settings` contained internal IPs and UNC paths.
- **Resolution**: All host/path values are externalized to `appsettings.json` placeholders, `appsettings.Development.json` (gitignored), or user-secrets.
- **Verification**: `grep -rEn '192\.168\.[0-9]+\.[0-9]+|\\\\[A-Za-z0-9]' src/ tests/` returns zero matches.

### #13 Low — SMTP password default in `EmailParams.cs`
- **Issue**: [#16](https://github.com/direct-marketing-services/freeflow-generator/issues/16)
- **Finding**: `EmailParams.cs` in `SkarbnicaNarodowa/DMS.Utilities` had a default value for `SenderEmailPassword`.
- **Resolution in this repo**: The new API does not include email in MVP. A forward-looking rule is documented: any future email module must use `IOptions<EmailOptions>` with user-secrets and must NOT have a default value for `SenderEmailPassword`. The source-audit test fails the build if any non-test source file contains `Password = "..."` or `SenderEmailPassword = "..."`.
- **Verification**: `grep -rEn 'SenderEmailPassword\s*=\s""[^""]+""' src/` returns zero matches.

---

## Part 2 — Tracked for separate SkarbnicaNarodowa modernization (out of scope for this repo)

Tracked in [#17](https://github.com/direct-marketing-services/freeflow-generator/issues/17).

| ID | Severity | Title | Affected file in SkarbnicaNarodowa |
|---|---|---|---|
| 2 | Critical | Hardcoded SMTP password | DMS.Utilities/MailSender/EmailParams.cs |
| 3 | High | AuthenticateUser ignores credentials | DMS.Utilities/Authenticate/AuthenticationService.cs |
| 4 | High | No role enforcement / RBAC | DMS.Utilities + WPF + DMS.Database |
| 6 | Medium | Stack traces in MessageBox | Clients/ConcatBatchesApp/Logic/BatchValidator.cs, BatchManager.cs |
| 8 | Medium | Batch number race condition | Clients/ConcatBatchesApp/Logic/BatchManager.cs |
| 9 | Medium | Workflow state validation missing | Clients/ConcatBatchesApp/Logic/BatchManager.cs |
| 10 | Medium | Trusting CSV money values | DMS.Database/Repository/BaseDB.cs, BatchValidator.cs |

These findings will be addressed in the SkarbnicaNarodowa modernization plan, not in this repository.

---

## Part 3 — Baseline hardening applied (audit + defense-in-depth)

1. **FluentValidation**: `GenerationRequestValidator` and `PrintRequestValidator` provide structured validation for generation and print endpoints.
2. **CSP header**: `Content-Security-Policy: default-src 'self'` is added to every HTTP response.
3. **Swagger gating**: Swagger/OpenAPI endpoints are only available when `ASPNETCORE_ENVIRONMENT` is `Development`.
4. **Path traversal protection**: Print requests must provide a fully-qualified path inside the configured `Printing:OutputDirectory`.
5. **Build-time source audit**: `SourceSecurityAuditTests` enforce net8.0 targeting and scan for hardcoded IPs, UNC paths, and inline password literals.

---

## Summary

All audit findings that touch the FreeFlowGenerator code path are either resolved in this repository or explicitly tracked for the separate SkarbnicaNarodowa modernization. The high overall risk rating from the audit is driven by the out-of-scope SkarbnicaNarodowa components; this repo's attack surface has been reduced to the printing, document generation, and configuration layers only.

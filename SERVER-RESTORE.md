---
document_id: OPS-RESTORE-TAHABAZAR-TABBLAZORPACKAGE-20261106
language: en
title: TahaBazar/TabBlazorPackage server recovery handoff
status: draft
version: 1.0
last_updated: 2026-11-06
canonical: true
---

# TahaBazar/TabBlazorPackage — source recovery

## Recorded source

- Repository: `TahaBazar/TabBlazorPackage`; recorded default branch `master`.
- Captured default-source commit: `cb2a7982e94d31354da1cca5e3c7c554dfc20928`.
- Clean source: `restore-core/source/TahaBazar__TabBlazorPackage.zip`; archive SHA-256 `0a03c362146cb09f0cf54b9135f133f1131b682925a70be99105f308ee8f76a9`.
- Expanded tracked source at capture: 801,769 bytes (0.001 GB), before Git history/dependencies/builds.

Reusable TabBlazor package source. Restore one checkout and the pinned toolchain, build/test locally and preserve package versions. Do not publish a NuGet/GitHub package or activate a publishing workflow merely to restore the source. No application database is required.

## Start after a workstation/server reinstall

1. Authenticate to this repository with operator-managed GitHub access and obtain one checkout. Read current README, AGENTS instructions if present, global.json and the current CI before installing tools.
2. Use the exact selected source/lockfiles; ignored dependency caches, duplicate worktrees, old build output and installers are not recovery inputs. Preserve tracked source/assets and package provenance.
3. If using a private backup, the operator supplies `<BACKUP_ROOT>` out of band. Verify the selected archive's SHA-256 and commit before extracting into isolated staging. The private `reports/SERVER-RESTORE-MASTER.md` contains the complete cross-project conversation handoff, validation proofs and owner decisions; those private details intentionally do not appear in this public repository.
4. This is a library recovery. Do not restore unrelated application databases, credentials, Windows/global IIS settings or private production data here. Do not publish packages, tags or release assets while recovering source.
5. Run the applicable build/test and record actual results. New source/dependency changes are separate work; a dated recovery record is not proof of current package compatibility or production readiness.

## Toolchain

- `global.json`: `10.0.0`; rollForward `latestMinor`.
- Framework evidence: net10.0

```text
dotnet restore TabBlazor.sln
dotnet test TabBlazor.sln -c Release
```

## پرامپت شروع مجدد

```text
مخزن TahaBazar/TabBlazorPackage را از روی SERVER-RESTORE.md و README و دستورهای جاری پروژه، با یک checkout سبک بازیابی کن. اگر سند در شاخه پیش‌فرض نبود، آن را از docs/server-restore-20261106 بخوان. اپراتور بکاپ خصوصی و گزارش کامل همه کارهای قبلی را در <BACKUP_ROOT>/reports/SERVER-RESTORE-MASTER.md معرفی می‌کند؛ آن گزارش را خصوصی بخوان و اطلاعات سایر پروژه‌ها یا کلیدها را در این مخزن عمومی قرار نده. نسخه سورس و هش آرشیو را تأیید، فقط ابزار لازم نصب و build/test مربوط را اجرا کن. هیچ package، tag یا release عمومی منتشر نکن و دیتابیس/تنظیمات پروژه دیگری را تغییر نده. نتیجه و فضای نهایی را گزارش کن.
```

# Сборка из исходников

Нужны Windows 10/11 (64-бит) и .NET 10 SDK.

    powershell -ExecutionPolicy Bypass -File build.ps1

- publish-full: работает без установки .NET
- publish-lite: нужен .NET 10 Desktop Runtime

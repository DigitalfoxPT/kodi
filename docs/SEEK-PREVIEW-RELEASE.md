# Kodi 21.3 Seek Preview - 2026.12.24

Esta release inclui as duas aplicações do projeto:

- `kodiapp-armeabi-v7a-release.apk`: Kodi 21.3 para Android TV ARMv7, com previews de navegação a partir de ficheiros BIF.
- `KodiSeekPreviewGenerator-win-x64.zip`: gerador de previews para Windows x64, com .NET e Windows App SDK incluídos. Extraia o ZIP completo e abra `KodiSeekPreviewGenerator/Kodi.exe` e mantenha a pasta `Data` ao lado.
- `SHA256SUMS.txt`: hashes SHA-256 dos dois downloads.

## Windows 11 26H2 x64

- WinUI e Runtime do Windows App SDK passam de 2.7.0 para 2.7.2.
- .NET passa de 10.0.15 para 10.0.16 (SDK 10.0.405). O ZIP inclui o runtime.
- FFmpeg 9.1 com verificação SHA-256. A versão completa consta de `Data/FFMPEG-VERSION.txt`.
- Verificação do runtime incluído, testes de escrita BIF, auditoria NuGet e testes de arranque da aplicação e do launcher.

## Android TV ARMv7

O APK é o mesmo da [versão de outubro](https://github.com/DigitalfoxPT/kodi/releases/tag/seek-preview-2026.10.10). A publicação verifica o SHA-256 original e a assinatura do APK. Se já instalou essa versão, basta atualizar o gerador Windows.

## Dependências nativas pendentes

O APK mantém OpenSSL 1.1.1w, libcurl 8.10.0, libxml2 2.10.3 e FFmpeg 6.0.1 herdados do Kodi 21.3. OpenSSL 1.1.1 está [fora do suporte público](https://openssl-corporation.org/blog/2023-06-15-1.1.1-EOL-Reminder.html) e existem [avisos de segurança posteriores para libcurl 8.10.0](https://curl.se/docs/vuln-8.10.0.html). Estas dependências precisam de migração ou revisão de correções com testes de compatibilidade Android; não foram atualizadas nesta release. A auditoria NuGet cobre apenas o gerador Windows.

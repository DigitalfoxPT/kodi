# Kodi 21.3 Seek Preview - 2026.12.27

Esta release inclui as duas aplicações do projeto:

- `kodiapp-armeabi-v7a-release.apk`: Kodi 21.3 para Android TV ARMv7, com previews de navegação a partir de ficheiros BIF.
- `KodiSeekPreviewGenerator-win-x64.zip`: gerador de previews para Windows x64, com .NET e Windows App SDK incluídos. Extraia o ZIP completo e abra `KodiSeekPreviewGenerator/Kodi.exe` e mantenha a pasta `Data` ao lado.
- `SHA256SUMS.txt`: hashes SHA-256 dos dois downloads.

## Windows 11 26H2 x64

- A janela acompanha os temas claro e escuro do Windows. Os cartões de biblioteca, progresso e atividade estão centrados e os contadores ficam visíveis com a janela maximizada.
- A [compilação Windows 68dd86d](https://github.com/DigitalfoxPT/kodi/commit/68dd86d9faf43b32ac8a723eddbddb22c1863990) inclui o FFmpeg N-130976-g4bb3912254 com dav1d para acelerar a descodificação AV1 por CPU.
- As imagens continuam a ser geradas de 10 em 10 segundos. O formato BIF mantém-se. O gerador reutiliza os ficheiros válidos e atualizados.
- Inclui .NET 10.0.16 e Windows App SDK 2.7.2.
- Verificação do runtime incluído, testes de escrita BIF, auditoria NuGet e testes de arranque da aplicação e do launcher.

## Android TV ARMv7

O APK é o mesmo da [versão de 24 de dezembro](https://github.com/DigitalfoxPT/kodi/releases/tag/seek-preview-2026.12.24). A publicação verifica o SHA-256 original e a assinatura do APK. Se já instalou essa versão, basta atualizar o gerador Windows.

## Dependências nativas pendentes

O APK mantém OpenSSL 1.1.1w, libcurl 8.10.0, libxml2 2.10.3 e FFmpeg 6.0.1 herdados do Kodi 21.3. OpenSSL 1.1.1 está [fora do suporte público](https://openssl-corporation.org/blog/2023-06-15-1.1.1-EOL-Reminder.html) e existem [avisos de segurança posteriores para libcurl 8.10.0](https://curl.se/docs/vuln-8.10.0.html). Estas dependências precisam de migração ou revisão de correções com testes de compatibilidade Android; não foram atualizadas nesta release. A auditoria NuGet cobre apenas o gerador Windows.

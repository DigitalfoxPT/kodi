# Kodi 21.3 Seek Preview - 2026.12.28

Esta release inclui as duas aplicações do projeto:

- `kodiapp-armeabi-v7a-release.apk`: Kodi 21.3 para Android TV ARMv7, com previews de navegação a partir de ficheiros BIF.
- `KodiSeekPreviewGenerator-win-x64.zip`: gerador de previews para Windows x64, com Native AOT e Windows App SDK. Extraia o ZIP completo, abra `KodiSeekPreviewGenerator/Kodi.exe` e mantenha a pasta `Data` ao lado.
- `SHA256SUMS.txt`: hashes SHA-256 dos dois downloads.

## Windows 11 26H2 x64

- A compilação Native AOT reduz o tamanho do pacote e acelerou o primeiro arranque nos testes locais. Não é preciso instalar o .NET.
- No topo da janela, escolha **Sistema**, **Claro** ou **Escuro** no botão **Tema**. A preferência fica guardada e pode mudar de tema durante a geração.
- Ao fechar a janela durante a geração, a aplicação aguarda o cancelamento e a limpeza dos temporários.
- O gerador mantém a última pasta e reutiliza os BIF válidos. O formato e os intervalos de 10 segundos continuam iguais.
- Inclui Windows App SDK 2.7.2 e FFmpeg N-130976-g4bb3912254 com dav1d para AV1.

## Android TV ARMv7

O APK é o mesmo da [versão de 27 de dezembro](https://github.com/DigitalfoxPT/kodi/releases/tag/seek-preview-2026.12.27). A publicação verifica o SHA-256 original e a assinatura do APK. Se já instalou essa versão, basta atualizar o gerador Windows.

## Dependências nativas pendentes

O APK mantém OpenSSL 1.1.1w, libcurl 8.10.0, libxml2 2.10.3 e FFmpeg 6.0.1 herdados do Kodi 21.3. OpenSSL 1.1.1 está [fora do suporte público](https://openssl-corporation.org/blog/2023-06-15-1.1.1-EOL-Reminder.html) e existem [avisos de segurança posteriores para libcurl 8.10.0](https://curl.se/docs/vuln-8.10.0.html). Estas dependências precisam de migração ou revisão de correções com testes de compatibilidade Android; não foram atualizadas nesta release. A auditoria NuGet cobre apenas o gerador Windows.

# Kodi 21.3 Seek Preview

O gerador Windows cria um ficheiro `.bif` junto de cada vídeo, com imagens a cada 10 segundos. O Kodi para Android TV lê essas imagens quando utiliza as setas do comando.

## Windows 11 26H2 x64

1. Descarregue o [ZIP do gerador Windows 11 26H2 x64](https://github.com/DigitalfoxPT/kodi/releases/latest/download/KodiSeekPreviewGenerator-win-x64.zip).
2. Extraia o ZIP completo. Abra `KodiSeekPreviewGenerator/Kodi.exe` e mantenha a pasta `Data` ao lado.
3. Clique em **Escolher pasta**, selecione a pasta principal dos vídeos e clique em **Analisar e gerar previews**.

No topo, **Tema** permite escolher **Sistema** (predefinição), **Claro** ou **Escuro**. A mudança é imediata e fica guardada para a próxima abertura.

O gerador é compilado com Native AOT (.NET 10) e inclui Windows App SDK 2.7.2 e FFmpeg N-130976-g4bb3912254 com dav1d para AV1. Não é necessário instalar o .NET. Os BIF válidos e atualizados são reutilizados.

## Android TV ARMv7

[Descarregar o APK do Kodi 21.3 Seek Preview](https://github.com/DigitalfoxPT/kodi/releases/latest/download/kodiapp-armeabi-v7a-release.apk). É o mesmo APK de 10 de outubro de 2026. Se já tem essa versão, basta atualizar o gerador Windows.

O Kodi precisa de acesso aos ficheiros `.bif` junto dos respetivos vídeos.

No tema Estuary, use as setas esquerda e direita para escolher uma imagem. Prima **OK** para avançar até à posição selecionada ou **Voltar** para cancelar.

## Verificar os downloads

Descarregue [SHA256SUMS.txt](https://github.com/DigitalfoxPT/kodi/releases/latest/download/SHA256SUMS.txt). Na pasta dos downloads, execute o comando correspondente no PowerShell e compare o valor de `Hash` com a linha do mesmo ficheiro.

```powershell
Get-FileHash .\KodiSeekPreviewGenerator-win-x64.zip -Algorithm SHA256
Get-FileHash .\kodiapp-armeabi-v7a-release.apk -Algorithm SHA256
```

[Guia técnico](docs/ANDROID-TV-SEEK-PREVIEW.md) · [Numeração das versões](docs/ANDROID-TV-SEEK-PREVIEW.md#numeração-das-versões) · [Notas da versão](https://github.com/DigitalfoxPT/kodi/releases/latest) · [Documentação do gerador](tools/windows/KodiSeekPreviewGenerator/README.md)

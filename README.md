# Kodi 21.3 Seek Preview

Gerador portátil de pré-visualizações para **Windows 11 26H2 x64**. O executável `Kodi.exe` percorre a pasta de vídeos e as subpastas e cria um ficheiro `.bif` por vídeo, com imagens de 10 em 10 segundos. Cada BIF fica junto do vídeo, com o mesmo nome-base.

## Descarregar e usar

1. Descarregue o [ZIP do gerador Windows 11 26H2 x64](https://github.com/DigitalfoxPT/kodi/releases/download/seek-preview-win11-26h2-2026.12.05.1/KodiSeekPreviewGenerator-win-x64.zip).
2. Extraia o ZIP completo. Abra `KodiSeekPreviewGenerator/Kodi.exe` e mantenha a pasta `Data` ao lado.
3. Clique em **Escolher pasta**, selecione a pasta principal dos vídeos e clique em **Analisar e gerar previews**.

O ZIP inclui o .NET, o Windows App SDK e o FFmpeg. O gerador reutiliza os BIF válidos e atualizados.

[Notas da versão e checksum SHA-256](https://github.com/DigitalfoxPT/kodi/releases/tag/seek-preview-win11-26h2-2026.12.05.1) · [Documentação do gerador](tools/windows/KodiSeekPreviewGenerator/README.md)

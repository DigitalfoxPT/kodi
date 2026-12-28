# Guia da branch android-tv-seek-preview

## Objetivo e funcionamento

Este fork acrescenta ao Kodi 21.3 uma navegação por imagens no Android TV. O trabalho de descodificar os vídeos e extrair imagens acontece previamente no Windows. Para `Episodio.mkv`, o gerador escreve `Episodio.bif` ao lado do vídeo. O Android usa o índice do BIF para ler apenas o JPEG correspondente ao instante selecionado.

```text
Windows: vídeos → FFmpeg → JPEGs a cada 10 segundos → um BIF por vídeo
Android: esquerda/direita → instante selecionado → índice BIF → JPEG → Estuary
         OK → seek para o instante selecionado; Voltar → cancelar
```

O Windows gera os ficheiros numa pasta local ou numa partilha acessível. O Kodi precisa de conseguir ler o vídeo e o BIF correspondente através do seu sistema de ficheiros. Não existe uma base global de previews. Copiar apenas o vídeo não disponibiliza as imagens.

## Comportamento no Android

- As ações `StepBack`/`SmallStepBack` e `StepForward`, normalmente associadas às setas, ativam o preview quando existe um sidecar BIF com pelo menos 64 bytes.
- O primeiro toque seleciona a marca de 10 segundos anterior ou seguinte à posição atual; os seguintes mudam exatamente 10 segundos. Por exemplo, em 00:37, direita seleciona 00:40 e esquerda seleciona 00:30.
- A reprodução pausa se o player permitir e estiver a reproduzir. OK confirma o seek; Voltar cancela sem alterar a posição. A reprodução retoma apenas se a funcionalidade a tiver pausado.
- Estuary mostra cinco imagens: posição selecionada, -20 s, -10 s, +10 s e +20 s. Os instantes são limitados à duração disponível. O painel não aparece em Live TV.
- Sem BIF, as ações seguem a navegação normal do Kodi. Um BIF corrompido pode ativar o painel mas não produzir uma imagem; o leitor rejeita cabeçalhos, offsets e tamanhos inválidos.
- `Player.SeekPreview` e `Player.SeekPreview(offsetEmSegundos)` fornecem as imagens à skin. O URL de textura contém o instante e uma versão baseada em tamanho/data do BIF, para evitar reutilizar imagens antigas após a sua substituição.
- Abrir ou fechar um vídeo limpa o estado pendente. A interceção das ações de preview e os labels específicos são condicionados por `TARGET_ANDROID`.

## Comportamento do gerador Windows

Aplicação WinUI 3 para Windows 11 26H2 x64, em português, distribuída como ZIP com runtimes e FFmpeg incluídos. `Kodi.exe` abre `Data/KodiSeekPreviewGenerator.App.exe`.

- Procura recursivamente vídeos nas extensões definidas em `PreviewGenerator.cs`; ignora pastas inacessíveis e processa vídeos sequencialmente.
- Gera um `.bif` por vídeo. Ignora sidecars válidos cuja data seja igual ou posterior à do vídeo. A validação exige a revisão `KSPG2`, pelo que ficheiros produzidos pelo gerador antigo são regenerados.
- Extrai o primeiro frame de cada intervalo absoluto de 10 segundos, com largura máxima de 480 px e proporção preservada. O filtro `select` evita o desvio de aproximadamente 5 segundos que existia com `fps=1/10`.
- Escreve primeiro num ficheiro temporário ao lado do BIF final e substitui-o depois da geração. Cancelar termina o FFmpeg e tenta remover JPEGs e ficheiros temporários.
- Guarda a última pasta em `%LOCALAPPDATA%/KodiSeekPreviewGenerator/settings.json`. Ao reabrir, inicia automaticamente a análise/geração se essa pasta ainda existir. Não instala um serviço nem corre quando a aplicação está fechada.

Veja [as instruções do gerador](../tools/windows/KodiSeekPreviewGenerator/README.md) para utilização, compilação e formato BIF.

## Mapa do código

| Responsabilidade | Ficheiros |
| --- | --- |
| Ações, seleção temporal, pausa, confirmação e cancelamento | `xbmc/SeekHandler.cpp`, `xbmc/SeekHandler.h` |
| Labels de tempo e imagem para a skin | `xbmc/guilib/guiinfo/PlayerGUIInfo.cpp`, `xbmc/GUIInfoManager.cpp`, `xbmc/guilib/guiinfo/GUIInfoLabels.h` |
| Leitura do índice BIF, JPEG e validação de limites | `xbmc/video/VideoGeneratedImageFileLoader.cpp` |
| Suporte dos URLs de imagem na cache | `xbmc/TextureCache.cpp`, `xbmc/TextureCacheJob.cpp` |
| Registo e visibilidade do diálogo de preview | `xbmc/dialogs/GUIDialogSeekPreview.*`, `xbmc/guilib/GUIWindowManager.cpp`, `xbmc/guilib/WindowIDs.h`, `xbmc/dialogs/CMakeLists.txt` |
| Reset do estado na abertura/fecho do vídeo e diálogo | `xbmc/application/ApplicationPlayer.cpp`, `xbmc/application/Application.cpp` |
| Layout das cinco imagens | `addons/skin.estuary/xml/DialogSeekPreview.xml`, `addons/skin.estuary/xml/VideoOSD.xml` |
| Extração genérica de thumbnails por instante | `xbmc/cores/VideoPlayer/DVDFileInfo.cpp`, `xbmc/cores/VideoPlayer/DVDFileInfo.h` |
| UI, pasta guardada e launcher Windows | `tools/windows/KodiSeekPreviewGenerator/src/KodiSeekPreviewGenerator.App/`, `src/KodiSeekPreviewGenerator.Launcher/` dentro da mesma pasta |
| Pesquisa de vídeos e substituição segura do BIF | `tools/windows/KodiSeekPreviewGenerator/src/KodiSeekPreviewGenerator.Core/PreviewGenerator.cs` |
| Comando FFmpeg e progresso | `tools/windows/KodiSeekPreviewGenerator/src/KodiSeekPreviewGenerator.Core/FfmpegRunner.cs` |
| Escrita e validação BIF | `tools/windows/KodiSeekPreviewGenerator/src/KodiSeekPreviewGenerator.Core/BifFile.cs` |

## Compilação e publicação

O [workflow conjunto](../.github/workflows/release-seek-preview.yml) publica o ZIP Windows x64, o APK Android TV ARMv7 e `SHA256SUMS.txt`. A versão 1.0.0 usa o APK de outubro sem alterações. O job de publicação verifica o SHA-256 face ao ficheiro original e valida a assinatura com `apksigner`.

### Numeração das versões

A partir de `1.0.0`, o Seek Preview segue a numeração semântica `MAJOR.MINOR.PATCH`. A etiqueta Git da release conjunta é o número exato, sem prefixo, data ou quarto componente. O número do Kodi de base (21.3) é independente.

| Alteração desde a última release | Exemplo |
| --- | --- |
| Correções, otimizações ou atualização de dependências compatíveis | `1.0.0` → `1.0.1` → `1.0.2` |
| Funcionalidade nova compatível com as versões anteriores | `1.0.2` → `1.1.0` |
| Alteração incompatível, por exemplo um BIF que os leitores anteriores não conseguem abrir | `1.1.0` → `2.0.0` |

Escolha o incremento mais alto aplicável e reponha os componentes inferiores a zero. Uma atualização apenas do gerador também recebe uma nova versão conjunta, mesmo quando o APK é reutilizado. Consulte a [última release](https://github.com/DigitalfoxPT/kodi/releases/latest) antes de escolher o número. Preserve as etiquetas históricas e nunca reutilize um número publicado.

### Preparar a próxima versão

1. Na branch `android-tv-seek-preview`, defina `RELEASE_TAG` no workflow conjunto e use o mesmo número no título `# Kodi 21.3 Seek Preview - MAJOR.MINOR.PATCH` das notas. A publicação verifica que os dois valores coincidem.
2. Verifique as alterações aos projetos. Alterações apenas ao gerador Windows, aos README e aos workflows indicados em `paths-ignore` não iniciam a publicação conjunta.
3. Atualize as [notas da versão](SEEK-PREVIEW-RELEASE.md) por último. Um push com alterações a esse ficheiro inicia a publicação. Por predefinição, a execução compila ambas as aplicações. Use `[skip ci]` na mensagem para uma correção exclusivamente documental sem publicação.
4. Apenas se pretender distribuir exatamente o APK de outubro de 2026, inclua `[reuse-apk-2026.10.10]` na mensagem do último commit do push. O marcador identifica o APK original, independentemente do número da release. A cópia verificada está disponível em `1.0.0`. Não a utilize após alterações ao leitor ou ao formato BIF.
5. Confirme os três ficheiros, os dois SHA-256 e os links `releases/latest` do [README](../README.md). Os artefactos temporários do Actions expiram após 30 dias.

O [workflow exclusivo do Windows](../.github/workflows/release-seek-preview-generator.yml) usa etiquetas técnicas `seek-preview-generator-MAJOR.MINOR.PATCH` e não substitui a release conjunta. Publica apenas o ZIP e o respetivo SHA-256. Antes de o usar, reveja as notas fixas desse workflow.

### Ambiente de compilação

- [Android TV](../.github/workflows/build-android-tv.yml). Ubuntu 22.04, Java 17, NDK 21.4.7075529, plataforma Android 34, Build Tools 33.0.1 e API NDK 30. A compilação ARMv7 requer o segredo `ANDROID_KEYSTORE_BASE64` para preservar a assinatura.
- [Windows](../.github/workflows/build-seek-preview-generator.yml). Windows Server 2025, .NET SDK 10.0.405, Native AOT com .NET 10.0.16, WinUI e Runtime do Windows App SDK 2.7.2. O processo verifica o SHA-256 do FFmpeg N-130976-g4bb3912254, confirma o suporte para dav1d, testa a aplicação e compila o launcher com as ferramentas C++ do Visual Studio.

Na raiz do repositório, com o SDK indicado, execute os testes e publique a aplicação Windows localmente.

```powershell
dotnet run --project tools/windows/KodiSeekPreviewGenerator/tests/KodiSeekPreviewGenerator.Core.SmokeTests/KodiSeekPreviewGenerator.Core.SmokeTests.csproj --configuration Release
dotnet publish tools/windows/KodiSeekPreviewGenerator/src/KodiSeekPreviewGenerator.App/KodiSeekPreviewGenerator.App.csproj --configuration Release --runtime win-x64 --self-contained true --property Platform=x64 --output work/publish/Data
```

O comando `dotnet publish` cria apenas a aplicação. Para incluir o FFmpeg e compilar o launcher, siga o workflow Windows. Para o Android, siga o workflow e [o guia original](README.Android.md).

## Validação e manutenção

Os testes BIF verificam cabeçalho, contagem, intervalo, timestamps, sentinel, revisão do gerador e rejeição de magic corrompido. O CI Windows verifica que a aplicação e o launcher abrem uma janela; isso não substitui um teste completo com vídeos reais. A compilação APK não substitui os testes numa Android TV física.

Para testar manualmente: vídeo com BIF e sem BIF; navegação em 00:37; OK e Voltar; vídeo previamente pausado; princípio/fim do vídeo; sidecar substituído; ficheiro numa partilha; cancelamento e reabertura do gerador.

As [notas da release](SEEK-PREVIEW-RELEASE.md) identificam as bibliotecas atualizadas e a origem do APK. As dependências nativas do Kodi 21.3 continuam antigas: OpenSSL 1.1.1w, libcurl 8.10.0, libxml2 2.10.3 e FFmpeg 6.0.1. OpenSSL 1.1.1 está fora de suporte público e existem avisos posteriores para libcurl. A migração precisa de adaptar e testar o build Android; a auditoria NuGet não cobre estas bibliotecas.

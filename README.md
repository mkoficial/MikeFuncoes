# Claude Mod (protótipo experimental)

Projeto de pesquisa para validar a integração com o EriMods Celular no Among Us Android.

## Estado desta versão (0.2.0)

- Plugin BepInEx IL2CPP carrega no ambiente informado, conforme o `LogOutput.log` enviado pelo usuário.
- Configuração de duração pretendida: 5, 10 ou 15 segundos.
- Configuração de quantidade pretendida: 1 a 5 armadilhas.
- Sondas experimentais para `PlayerControl.ReportDeadBody()` (registrar o jogador que solicita a reunião) e `MeetingHud.Start()` (registrar o início da reunião).
- GitHub Actions compila o projeto e publica o resultado como Artifact.

**A armadilha ainda não está implementada.** Esta versão só tenta detectar o início da reunião. Não mata jogadores, não altera o botão de reunião e não envia RPCs.

## Próximo teste

1. Baixe o Artifact `ClaudeMod-DLL` da execução mais recente do workflow.
2. Substitua a DLL antiga na pasta de plugins do EriMods.
3. Abra uma sala privada de teste e inicie uma reunião usando o botão de emergência.
4. Envie o novo `LogOutput.log`.

O resultado esperado, se os hooks forem compatíveis, são linhas contendo `SONDA: PlayerControl.ReportDeadBody() chamado` e `SONDA: MeetingHud.Start() foi chamado`. Se não aparecerem, envie o log completo para ajustar a integração. Não teste em salas públicas.

## Ambiente informado para os testes

- Among Us: 2026.12.1.
- EriMods Celular: 1.20.1.
- Android ARM64.
- Android API level 36, conforme o log.
- Servidor anteriormente informado: CriCri BR; os testes de desenvolvimento devem ocorrer em sala privada.

## Limitações e segurança

O carregamento do plugin está confirmado pelo log, mas isso não valida a compatibilidade de hooks Harmony com as classes IL2CPP dessa instalação. O código de detecção é experimental e precisa ser confirmado no aparelho.

A implementação futura deverá respeitar a autoridade do host e ser testada somente em sala privada com participantes cientes. Este projeto não tenta contornar anti-cheat, validação do servidor ou regras de servidores de terceiros.

## Compilar

1. Abra a aba **Actions** do repositório.
2. Execute **Build ClaudeMod** usando **Run workflow**, ou faça push de uma alteração em C#.
3. Baixe o Artifact **ClaudeMod-DLL** da execução concluída.

Uma compilação bem-sucedida confirma apenas que o código compila para o framework configurado. Não confirma que o hook funciona no jogo.

## Referência técnica

A DLL de referência enviada para análise não é incorporada nem modificada por este projeto.

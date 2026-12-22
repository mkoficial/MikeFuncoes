# Claude Mod (protótipo experimental)

Projeto de pesquisa para avaliar compatibilidade com o EriMods Celular no Among Us Android.

## Estado atual

- Plugin inicial baseado em BepInEx IL2CPP.
- Configuração de duração pretendida: 5, 10 ou 15 segundos.
- Configuração de quantidade pretendida: 1 a 5 armadilhas.
- GitHub Actions compila o projeto e publica o resultado como Artifact.

**A habilidade ainda não está implementada.** A DLL compilada anteriormente é somente um esqueleto: ela não cria a armadilha, não altera o botão de reunião e não executa nenhuma ação de jogo.

## Ambiente informado para os testes

- Among Us: 2026.12.1.
- EriMods Celular: 1.20.1.
- Android.
- Servidor informado: CriCri BR.

Essas versões foram informadas pelo usuário e ainda não foram validadas em execução por este projeto.

## Limitações e segurança

O framework BepInEx documenta suporte IL2CPP, mas isso, isoladamente, não comprova suporte à combinação específica de Android, EriMods e Among Us usada aqui. A documentação oficial do Among Us também explica que mods host-only dependem de autoridade do host e têm limitações; alterações de gameplay podem exigir registro e autorização próprios.

O desenvolvimento deve ser validado em uma sala privada/de teste, com participantes cientes. Este projeto não implementa nem tenta contornar proteções, anti-cheat, validação ou regras de servidores de terceiros.

## Compilar

1. Abra a aba **Actions** do repositório.
2. Execute **Build ClaudeMod** usando **Run workflow**, ou faça push de uma alteração em C#.
3. Baixe o Artifact **ClaudeMod-DLL** da execução concluída.

Uma compilação bem-sucedida confirma apenas que o código compila para o framework configurado. Não confirma que o EriMods Android carrega a DLL nem que a mecânica funciona no jogo.

## Referência técnica

A DLL de referência enviada para análise não é incorporada nem modificada por este projeto. O código de integração com o jogo só deve ser escrito depois de confirmar as APIs e assemblies compatíveis com a versão móvel exata.

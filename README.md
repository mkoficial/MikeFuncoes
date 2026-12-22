# Claude Mod (protótipo)

Projeto Android/IL2CPP para o EriMods 1.9.0, compilado por GitHub Actions.

## Estado atual

- Estrutura inicial BepInEx IL2CPP.
- Configuração de duração: 5, 10 ou 15 segundos.
- Configuração de quantidade: 1 a 5 armadilhas.
- Workflow do GitHub Actions para compilar e publicar a DLL como Artifact.

**Ainda não implementa a armadilha no jogo.** A integração do botão de reunião, a atribuição da função ao impostor host e a sincronização da eliminação precisam ser ligadas às APIs/assemblies exatas da build instalada do Among Us e do EriMods. Não é correto simular essa parte nem prometer compatibilidade com CriCri BR sem teste.

## Compilar

1. Abra a aba **Actions** do repositório.
2. Execute **Build ClaudeMod** usando **Run workflow**, ou faça push de uma alteração em C#.
3. Baixe o Artifact **ClaudeMod-DLL** da execução concluída.

## Alvo

- Among Us informado pelo usuário: 2026.12.1.
- EriMods informado pelo usuário: 1.9.0.
- Framework observado na DLL de referência: BepInEx IL2CPP / .NET 6.

A DLL enviada como referência não é incorporada nem modificada por este projeto.

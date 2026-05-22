# Telas de Ajuda — AutoGestor Oficinas

## Objetivo

As telas de ajuda transformam a documentação técnica de funcionalidades em linguagem acessível para o usuário final. Cada funcionalidade do sistema tem uma entrada na ajuda com: resumo, onde encontrar, como usar, regras importantes, dúvidas comuns e dicas.

---

## Rotas

| Rota | Acesso | Conteúdo |
|------|--------|----------|
| `/ajuda` | Público (sem login) | Ajuda para a área deslogada |
| `/ajuda-interna` | Requer login | Ajuda para a área logada |

- `/ajuda` não usa guard — qualquer visitante pode acessar.
- `/ajuda-interna` usa `AuthGuard` — redireciona para `/login` se não autenticado.
- Ambas as rotas usam o mesmo componente `AjudaComponent`, diferenciado pela propriedade `data: { area }` na rota.

---

## Onde o conteúdo fica

```
FrontendPWA/src/app/core/help/
├── ajuda.models.ts              ← interfaces TypeScript (ItemAjuda, DuvidaComum)
├── area-deslogada-help.ts       ← conteúdo da ajuda pública
└── area-logada-help.ts          ← conteúdo da ajuda interna

FrontendPWA/src/app/pages/ajuda/
├── ajuda.component.ts           ← componente compartilhado (carrega dados via route.data)
├── ajuda.component.html         ← template único para ambas as telas
└── ajuda.component.scss         ← estilos responsivos
```

---

## Como o componente funciona

O `AjudaComponent` lê `route.snapshot.data['area']` para saber qual conteúdo carregar:

- `area === 'deslogada'` → carrega `AREA_DESLOGADA_HELP`
- `area === 'logada'` → carrega `AREA_LOGADA_HELP`

A busca filtra em tempo real sobre título, categoria, resumo, regras, passos e dúvidas de todos os itens. Os filtros de categoria são gerados automaticamente a partir das categorias presentes nos dados.

---

## Como adicionar uma nova ajuda

1. Abra o arquivo correspondente:
   - Funcionalidade pública → `area-deslogada-help.ts`
   - Funcionalidade autenticada → `area-logada-help.ts`

2. Adicione um novo objeto `ItemAjuda` ao array, seguindo a estrutura:

```typescript
{
  id: 'id-unico-kebab-case',
  categoria: 'Nome da Categoria',
  titulo: 'Título visível ao usuário',
  resumo: 'Descrição simples do que a funcionalidade faz.',
  ondeEncontrar: 'Onde o usuário encontra no sistema.',
  comoUsar: [
    'Passo 1.',
    'Passo 2.',
    'Passo 3.'
  ],
  regrasImportantes: [
    'Regra ou restrição importante.',
    'Outra regra.'
  ],
  duvidasComuns: [
    { pergunta: 'Pergunta comum?', resposta: 'Resposta clara.' }
  ],
  observacoes: [
    'Dica útil para o usuário.'
  ]
}
```

3. Se a categoria for nova, ela aparecerá automaticamente nos filtros da tela.

---

## Como revisar ajuda existente

1. Localize o item pelo `id` ou `titulo` no arquivo de conteúdo.
2. Atualize os campos necessários: `resumo`, `comoUsar`, `regrasImportantes`, etc.
3. Não altere o `id` de itens existentes — ele é usado como chave no accordion.

---

## Como remover uma ajuda

Remova o objeto completo do array no arquivo de conteúdo. Se a categoria ficar vazia, o botão de filtro some automaticamente.

---

## Onde os links para a ajuda aparecem

| Local | Link |
|-------|------|
| Navbar (desktop e mobile) | `/ajuda` (deslogado) ou `/ajuda-interna` (logado) |
| Rodapé interno da tela de ajuda | "Voltar ao painel" (`/dashboard`) ou "Voltar ao início" (`/`) |

---

## Relação com a documentação técnica

| Arquivo de documentação | Arquivo de conteúdo da ajuda |
|-------------------------|------------------------------|
| `docs/funcionalidades/area-deslogada.md` | `core/help/area-deslogada-help.ts` |
| `docs/funcionalidades/area-logada.md` | `core/help/area-logada-help.ts` |

A documentação técnica (`.md`) descreve o sistema para desenvolvedores e IAs.
Os arquivos de conteúdo (`.ts`) descrevem o sistema para usuários finais.
**Ambos devem ser atualizados na mesma tarefa quando houver mudança funcional.**

---

## Regra de manutenção

Sempre que uma funcionalidade for criada, alterada ou removida:

1. Atualizar `docs/funcionalidades/area-deslogada.md` ou `area-logada.md`.
2. Atualizar `core/help/area-deslogada-help.ts` ou `area-logada-help.ts`.
3. Verificar se a categoria ainda faz sentido.
4. Verificar se os passos de "como usar" ainda refletem o comportamento atual.
5. Atualizar este README se houver mudança estrutural.

*Última atualização: 2026-05-15*

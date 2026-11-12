### Template: Feature

# [Feature] [Título conciso]

**Tipo:** Feature
**Dependências:** [Listar dependências se houver ou "Nenhuma"]

## 📝 Contexto e Descrição
[Problema atual e impacto. SEM solução técnica aqui.]

## 📖 História do Usuário
**Como um** [Perfil], **Eu quero** [Ação], **Para que** [Valor de negócio mensurável].

## 📏 Regras de Negócio
* **RN-01:** [Regra verificável]
* **RN-02:** [Regra verificável]

## ✅ Critérios de Aceite (BDD - Gherkin)
**Cenário 1: [Nome]** _(cobre RN-01)_
* **Dado** [contexto] **Quando** [ação] **Então** [resultado verificável]

**Esquema do Cenário: [Nome com variações]** _(cobre RN-02)_
* **Dado** [contexto] **Quando** informo <campo> **Então** [resultado esperado]
* **Exemplos:**
  | campo | resultado esperado |
  | valor1 | esperado1 |
  | valor2 | esperado2 |

## 🚦 Definição de Preparado (DoR)
* [ ] Regras de negócio e critérios de aceite validados com o PO
* [ ] Dependências resolvidas ou com responsável definido
* [ ] [Pendências específicas: dúvida em aberto, layout, acesso a ambiente etc.]

## ☑️ Definição de Pronto (DoD)
* [ ] Cenários cobertos por testes automatizados
* [ ] Code review aprovado
* [ ] [Itens específicos: documentação, migração etc.]

## 🔒 Requisitos Não Funcionais
* [Segurança, performance, LGPD, observabilidade ou "Não se aplica"]

## 🛠️ Notas Técnicas e Restrições
* [Arquitetura, tecnologias e padrões obrigatórios, sem trechos de código-fonte]

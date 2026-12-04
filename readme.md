# TCC - Caio Santos de Souza 

(Não mais presente em ambiente produtivo)

### Proof of Concept - Card Generator

Esse repositório versiona a implementação concreta da arquitetura proposta no Trabalho de Conclusão de Curso de Caio Santos de Souza.

O projeto consiste em um gerador de artefatos ágeis (cards) com auxílio de Inteligência Artificial (LLMs) e resgate de contexto via RAG para a geração dos mesmos.

### Organização:

##### Backend:
- Desenvolvido com a plataforma .NET, utilizando Clean Architecture para a separação de camadas (API, Application, Infrastructure e Domain).
- Padrão de projeto utilizado é o MediatR, para a criação de handlers, queries e eventos para a comunicação assíncrona.
- O projeto faz o uso abstrato do conceito de Ports And Adapters, para permitir o desacoplamento das unidades de execução do projeto, como o Banco Vetorial e A comunicação com a LLM utilizada.

##### Frontend:
- Desenvolvido em React, com uso de TypeScript.
- Biblioteca de componentes utilizada é a Material UI (MUI).
- Para o gerenciamento de estado, é utilizado o zustand.
- Para o roteamento, é utilizado o React Router DOM.

# HarNess - AI Agent Platform

Bem-vindo ao repositório oficial do projeto **HarNess**.

O **HarNess** é uma plataforma modular avançada projetada para a estruturação, execução e gerenciamento de agentes de Inteligência Artificial em ambientes de larga escala. O foco principal da arquitetura é garantir **alta disponibilidade, confiabilidade, resiliência e segurança robusta (anti-jailbreak/prompt injection)**, mantendo ao mesmo tempo uma facilidade de manutenção por meio do forte desacoplamento de seus componentes.

---

## 🏗 Arquitetura e Organização do Projeto

A solução foi concebida utilizando princípios de arquitetura modular. Cada pacote tem responsabilidades estritas e bem delineadas para compor o fluxo seguro e inteligente do Agente de IA. 

O sistema é dividido nos seguintes pacotes principais:

### 1. WebApp (Apresentação e Integração)
O pacote **WebApp** é o coração executável da solução e atua como a porta de entrada (API REST).
- **Responsabilidades:**
  - Inicialização de toda a aplicação e injeção de dependências.
  - Disponibilização das APIs REST (através do diretório `Controllers`).
  - Integração contínua e segura com aplicações Web, Mobile e sistemas de terceiros (B2B/B2C).
  - Ponto de integração central entre todos os módulos subjacentes da arquitetura.

### 2. Middleware (Segurança de Borda e Auditoria)
Antes que qualquer processamento de IA ocorra, o pacote **Middleware** age como um guardião das requisições.
- **Responsabilidades:**
  - Autenticação e Autorização (Controle de Acesso Baseado em Roles - RBAC).
  - Interceptação de requisições e validação estrita de tokens (JWT).
  - Auditoria completa das chamadas, garantindo rastreabilidade das ações de todos os usuários.
  - Validação rigorosa de permissões para isolar os contextos de execução.

### 3. Harness (Proteção Cognitiva do Agente)
O diferencial central de segurança do projeto. O pacote **Harness** atua como um firewall cognitivo para as requisições destinadas ao LLM/Agente.
- **Responsabilidades:**
  - Detecção e bloqueio de ataques de **Prompt Injection**.
  - Prevenção de tentativas de **Jailbreak** ou **Prompt Leaking**.
  - Monitoramento contra manipulação de contexto malicioso.
  - Proteção e sanitização do fluxo de raciocínio lógico do Agente, assegurando a integridade e previsibilidade das respostas, independentemente de inputs hostis.

### 4. Repositories (Persistência e Abstração de Dados)
O pacote **Repositories** abstrai completamente a infraestrutura de dados da lógica de negócios.
- **Responsabilidades:**
  - Operações estruturadas de CRUD (Create, Read, Update, Delete).
  - Desacoplamento da lógica de domínio das tecnologias de bancos de dados.
  - Implementação de padrões como *Repository* e *Unit of Work* para garantir integridade transacional.

### 5. Database (Gerenciamento Poliglota de Dados)
Este pacote é o responsável direto pela orquestração dos múltiplos motores de banco de dados adotados pela plataforma.
- **Tecnologias Suportadas:**
  - **PostgreSQL**: Para dados estruturados (Contas de usuários, perfis, e-mails, senhas com hash e permissões).
  - **ChromaDB**: Banco vetorial para o histórico semântico de conversas.
  - **Neo4j**: Banco de grafos/vetorial para gerenciamento da *SkillTree*.
  - **MongoDB / SQLite**: Suporte adicional para cenários específicos de telemetria ou ambientes menores.
- **Responsabilidades:**
  - Configuração, abstração e pooling de conexões de todos os bancos relacionais, NoSQL e Vetoriais.

### 6. SkillTree (Árvore de Habilidades e Evolução Contínua)
O pacote **SkillTree** dota o agente de IA de uma memória procedural evolutiva.
- **Dinâmica de Funcionamento:**
  - Quando o Agente resolve uma tarefa complexa de forma bem-sucedida, o processo de raciocínio, fluxo de execução, ferramentas utilizadas e decisões tomadas são extraídos.
  - Essa "receita" é consolidada em uma **Skill** reutilizável, que é então vetorizada e armazenada no **Neo4j**.
  - Diante de uma nova solicitação similar, o agente navega pelos vetores do Neo4j, localiza a Skill correspondente e reaproveita o conhecimento em vez de iniciar o processamento do zero (Zero-Shot).

---

## 🧠 Arquitetura de Persistência Semântica e Multi-Tenant

Para lidar com eficiência e isolamento, o **HarNess** emprega uma arquitetura robusta de dados baseada em múltiplos motores especializados:

### PostgreSQL (Dados Estruturados e Cadastrais)
Centraliza o controle de acesso e configurações globais. Todas as informações transacionais e cadastrais sensíveis (como credenciais de forma segura e dados de perfis) residem exclusivamente neste motor relacional.

### ChromaDB (Histórico de Interação Semântica)
O **ChromaDB** resolve o problema de limite de tokens e custo. O histórico de conversas *não* é anexado de forma linear. Cada interação é **vetorizada**. O agente realiza buscas semânticas neste banco para puxar *apenas* os trechos estritamente relevantes do passado, minimizando o volume de tokens injetados no LLM e maximizando a precisão do contexto.

### Estrutura Multi-Tenant Isolada
- A plataforma foi desenhada como *Multi-Tenant* desde a fundação.
- **Isolamento Lógico:** Cada *Tenant* (Organização/Cliente) possui seu próprio espaço lógico estrito dentro do banco vetorial.
- **Privacidade e Performance:** A recuperação de contexto, a vetorização do histórico do usuário e a busca na SkillTree ocorrem *exclusivamente* no escopo criptográfico/lógico daquele Tenant, eliminando riscos de vazamento de dados inter-organizacional e acelerando a busca.

---

## 🚀 Fluxo Geral de Execução (Ciclo de Vida da Requisição)

Quando um usuário dispara uma solicitação, o sistema orquestra os módulos na seguinte sequência:

1. **Recepção:** O usuário realiza uma chamada HTTP para a API REST no **WebApp**.
2. **Autorização:** O **Middleware** intercepta o request, decodifica o JWT e valida se o usuário possui permissão (Role/Tenant) para executar a ação.
3. **Inspeção de Borda:** O pacote **Harness** inspeciona minuciosamente a string de entrada para bloquear tentativas de *Prompt Injection* ou anomalias estruturais (Jailbreak).
4. **Infraestrutura:** A camada de **Repositories** estabelece a comunicação abstrata necessária com os motores no pacote **Database**.
5. **Recuperação Estratégica (SkillTree):** O **SkillTree** pesquisa no **Neo4j** se o agente já possui uma habilidade consolidada para a tarefa solicitada.
6. **Recuperação Semântica (Memória):** O agente faz uma query no **ChromaDB** para resgatar os recortes vetoriais mais relevantes de conversas anteriores daquele usuário/Tenant.
7. **Inferência:** O Agente de IA (LLM), agora armado com o conhecimento estruturado da Skill, o contexto histórico do ChromaDB, e protegido pelo Harness, processa a solicitação de forma segura.
8. **Consolidação:** Se a tarefa for classificada como inédita ou complexa, uma nova *Skill* é formatada, vetorizada e salva de volta no Neo4j, tornando a plataforma progressivamente mais inteligente.

---
*Desenvolvido para ambientes corporativos de alta disponibilidade, resilientes a ataques modernos e focados em escalabilidade estruturada.*

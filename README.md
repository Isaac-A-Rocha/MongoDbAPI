![C#](https://img.shields.io/badge/csharp-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white)
![.Net](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![MongoDB](https://img.shields.io/badge/MongoDB-%234ea94b.svg?style=for-the-badge&logo=mongodb&logoColor=white)
![Swagger](https://img.shields.io/badge/-Swagger-%23Clojure?style=for-the-badge&logo=swagger&logoColor=white)

🚀 ProdutoAPI - Core Business Engine

Uma API robusta e escalável desenvolvida em .NET 8 para o setor de varejo, focada na gestão de inventário em tempo real com persistência em banco de dados NoSQL (MongoDB).

🏗️ Arquitetura do Sistema

Lógica de Negócio: Implementada em C# com foco em Clean Code e métodos assíncronos (async/await) para alta performance.

Banco de Dados: MongoDB Atlas Cloud, utilizando modelagem flexível de documentos.

Padrões de Projeto: Repository Pattern para isolamento da camada de dados e Injeção de Dependência nativa.

Documentação: Swagger UI integrada para testes e visualização de endpoints.

🛡️ Segurança & Infraestrutura
Sanitização de Dados: Validação rigorosa de inputs para garantir integridade no banco.

CORS: Middleware configurado para comunicação segura entre origens específicas.

Tratamento de Erros: Sistema de logs e try-catch global para evitar falhas silenciosas.

📸 Demonstração da API (Swagger)
<img width="1656" height="840" alt="image" src="https://github.com/user-attachments/assets/83f2adb3-f479-42c8-a53a-e5fc0bb7816f" />



🚀 Funcionalidades

📋 Implementadas
✅ CRUD completo de Produtos (Create, Read, Update, Delete).
✅ Conexão resiliente com MongoDB Atlas.
✅ Busca otimizada por ID único.
✅ Suporte a campos de nome, descrição e preço com precisão decimal.

💾 Futuras
📊 Geração de relatórios de estoque em PDF.
🔐 Autenticação JWT para acesso administrativo.
📦 Integração com APIs de logística.

🚀 Como Executar
1. Clonar o repositório:
   ```bash
   git clone [https://github.com/Isaac-A-Rocha/MongoDbAPI.git](https://github.com/Isaac-A-Rocha/MongoDbAPI.git)

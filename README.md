# Patas & Companhia — Pet Shop

Trabalho prático de Desenvolvimento em C# e .NET Core — Sistemas de Informação, UNIPAM.

**Integrante(s):** João Paulo Araujo Cunha

**Domínio:** Pet shop — controle de estoque de produtos por categoria.

## Objetivo

Cadastrar, listar, editar e excluir categorias e produtos de um pet shop, com persistência PostgreSQL e API REST para produtos. A quantidade representa o estoque atual; alterações podem ser feitas pela edição do produto. Não há cadastro de clientes, vendas ou animais, preservando o limite de duas entidades principais do enunciado.

## Arquitetura

| Projeto | Responsabilidade |
| --- | --- |
| `PetShop.Domain` | Entidades, interfaces IRepository e IProdutoRepository, exceções. Não referencia outros projetos. |
| `PetShop.Infrastructure` | DbContext, mapeamentos, repositórios concretos e migrations PostgreSQL. |
| `PetShop.Application` | Serviços e validação das regras de negócio. |
| `PetShop.Web` | MVC, views Razor, formulários, DTO de resposta, API REST e injeção de dependências. |

Referências: Web → Application, Domain e Infrastructure; Application → Domain; Infrastructure → Domain. O acesso HTTP (MVC ou API) passa pelos serviços, que usam as interfaces de repositórios implementadas pela Infrastructure.

### Entidades

- **Categoria (1):** Id, Nome, Descricao, DataCadastro, Produtos (navegação). Quatro campos persistidos e uma navegação.
- **Produto (N):** Id, Nome, Preco, Quantidade, CategoriaId (FK), Categoria (navegação). Cinco campos persistidos e uma navegação.

Uma categoria pode ter zero ou muitos produtos; cada produto pertence a uma categoria existente. A listagem de produtos usa `Include` e seus formulários usam `SelectList`. Os formulários utilizam Tag Helpers e tokens antifalsificação.

### Regras de negócio

1. Uma categoria com produtos vinculados não pode ser excluída.
2. O preço deve ser positivo, com até duas casas decimais e no máximo 9.999.999.999,99.
3. A quantidade não pode ser negativa (zero é aceito).
4. Um produto deve pertencer a uma categoria existente.
5. A data de cadastro da categoria não pode ser futura; nomes e descrição são obrigatórios e têm tamanho limitado.

As regras são aplicadas em Application e lançam exceções tratadas pelos controllers. A chave estrangeira restritiva e constraints de preço e quantidade protegem adicionalmente o banco.

## Pré-requisitos

- SDK .NET 10 (não apenas o runtime). Confira com `dotnet --list-sdks`.
- PostgreSQL em execução (porta padrão 5432), com um usuário autorizado a criar o banco ou um banco vazio já criado e acessível ao usuário.
- Acesso à internet para a primeira restauração dos pacotes NuGet.
- Visual Studio compatível com .NET 10 (por exemplo, Visual Studio 2026 com a carga de trabalho ASP.NET e desenvolvimento Web), ou terminal/VS Code.
- Python 3 é opcional, apenas para o teste de integração incluído.

## Configuração do banco

O arquivo `PetShop.Web/appsettings.json` possui uma conexão de exemplo local, conforme o enunciado:

```text
Host=localhost;Port=5432;Database=trabalho_petshop;Username=postgres;Password=postgres
```

`postgres` como senha é somente um exemplo de desenvolvimento. Para usar outra senha sem publicá-la, configure uma variável de ambiente no terminal. No PowerShell:

```powershell
$env:ConnectionStrings__PetShop = 'Host=localhost;Port=5432;Database=trabalho_petshop;Username=postgres;Password=SUA_SENHA_LOCAL'
```

No Bash:

```bash
export ConnectionStrings__PetShop='Host=localhost;Port=5432;Database=trabalho_petshop;Username=postgres;Password=SUA_SENHA_LOCAL'
```

Substitua `SUA_SENHA_LOCAL` pela senha do seu PostgreSQL. Não publique a senha. Use o mesmo terminal para executar os comandos abaixo; se abrir outro terminal, configure a variável novamente. Não é necessário criar as tabelas manualmente. O EF pode criar o banco se o usuário tiver a permissão necessária.

## Como executar

Abra o terminal na pasta que contém `PetShop.sln` e `README.md`.

```bash
dotnet restore PetShop.sln
dotnet tool restore
dotnet build PetShop.sln
dotnet ef database update --project PetShop.Infrastructure --startup-project PetShop.Web --context PetShopDbContext
dotnet run --project PetShop.Web
```

Acesse <http://localhost:5080>. O banco começa vazio; crie uma categoria e depois produtos associados a ela. Não execute `migrations add InitialCreate`: a migration inicial já está versionada.

No Visual Studio, abra `PetShop.sln`, selecione PetShop.Web como projeto de inicialização, configure a conexão no ambiente que será usado pelo Visual Studio, aplique as migrations pelo terminal e execute. Caso a senha local seja diferente, iniciar pelo terminal configurado acima é a opção mais simples.

Para verificar a correspondência entre o modelo e a migration:

```bash
dotnet ef migrations has-pending-model-changes --project PetShop.Infrastructure --startup-project PetShop.Web --context PetShopDbContext
```

## Interface web

- `/` — resumo do estoque.
- `/Categorias` — CRUD completo de categorias.
- `/Produtos` — CRUD completo de produtos.

No formulário web use vírgula para centavos (ex.: `89,90`). No JSON use ponto (ex.: `89.90`).

## API REST de produtos

Base: `http://localhost:5080/api/produtos`.

| Método | Rota | Resposta de sucesso |
| --- | --- | --- |
| GET | `/api/produtos` | 200, lista JSON |
| GET | `/api/produtos/{id}` | 200, produto JSON |
| POST | `/api/produtos` | 201, produto JSON e Location |
| PUT | `/api/produtos/{id}` | 204, atualização sem corpo |
| DELETE | `/api/produtos/{id}` | 204, exclusão sem corpo |

Dados inválidos retornam 400; registros inexistentes retornam 404 nas operações por ID. O DTO de saída é plano, sem ciclos de navegação. Não há API para categorias, pois é opcional no trabalho.

### POST — cadastrar

Primeiro cadastre uma categoria pelo navegador e anote o ID exibido na listagem. Substitua `1` pelo ID real em `categoriaId`. No Postman selecione POST, URL `http://localhost:5080/api/produtos`, Body → raw → JSON e envie:

```json
{
  "nome": "Ração para cães 10 kg",
  "preco": 89.90,
  "quantidade": 15,
  "categoriaId": 1
}
```

Anote o `id` retornado (o ID do produto não precisa ser igual ao da categoria).

### PUT — atualizar

Selecione PUT e a URL `http://localhost:5080/api/produtos/1`, substituindo o último `1` pelo ID real do produto. Envie todos os campos:

```json
{
  "nome": "Ração para cães 10 kg",
  "preco": 94.90,
  "quantidade": 20,
  "categoriaId": 1
}
```

A resposta esperada é 204. Faça GET pelo ID para conferir os dados. O arquivo `PetShop.Web/PetShop.http` contém todas as requisições e casos de erro; ajuste os IDs nele. Não há necessidade de instalar Swagger.

## Testes

Com a aplicação rodando, em outro terminal na raiz da solução execute:

```bash
python scripts/teste_integracao.py
```

O teste usa apenas a biblioteca padrão Python e cria registros com nomes exclusivos; verifica CRUD via interface e API, retornos HTTP, validações, bloqueio de exclusão da categoria, exibição do nome da categoria e remove os registros de teste ao final. Em caso de falha pode restar um registro com prefixo `TestePetShop-`, que pode ser removido pela interface (primeiro produtos, depois categoria). Execute preferencialmente em banco de desenvolvimento.

Há também um workflow GitHub Actions em `.github/workflows/verificar.yml` que restaura, compila, aplica a migration em PostgreSQL temporário, confere alterações pendentes e executa o teste HTTP. Ele roda ao enviar o projeto ao GitHub, se Actions estiver habilitado.

### Conferência manual

- Cadastre categoria Rações, crie um produto e confira o nome da categoria na listagem.
- Edite categoria e produto; confirme a persistência recarregando a página.
- Tente excluir a categoria com produto vinculado: deve aparecer uma mensagem de erro.
- Tente cadastrar produto com preço negativo, quantidade negativa ou categoria inexistente via API: 400.
- Consulte um produto inexistente: 404. Crie um válido via API: 201.
- Exclua o produto e depois a categoria: ambas as operações devem funcionar.
- Reinicie o servidor para confirmar que os registros restantes continuam no PostgreSQL.

## Antes da entrega

Preencha os nomes completos no início do README, confirme o build e os testes no ambiente local/CI, não publique senhas e envie todos os arquivos versionados (incluindo migrations) ao GitHub ou GitLab. Entregue o link do repositório.

Este é um sistema acadêmico local sem autenticação. Não exponha diretamente à internet sem implementar autenticação, autorização e HTTPS.

# HotelSistema

Sistema web de gestão para hotel, desenvolvido em **ASP.NET Core MVC (.NET 10)** com banco de dados **PostgreSQL**.

O sistema cobre os cadastros básicos (hóspedes, fornecedores, produtos, localidades), o lançamento de **compras por NF-e** com atualização de estoque e custo médio, e a geração do **contas a pagar** a partir das condições de pagamento.

## Funcionalidades

**Cadastros**
- Hóspedes (pessoa física e jurídica)
- Fornecedores e transportadoras
- Produtos, marcas, grupos, unidades de medida e modelos
- Países, estados e cidades
- Formas e condições de pagamento (parcelas com percentual e dias de vencimento)

**Compras (NF-e de entrada)**
- Identificação da nota por modelo, série, número e fornecedor, sem permitir nota duplicada
- Itens com quantidade, preço unitário e desconto, além de frete, seguro, desconto da nota e outras despesas
- Total da NF-e e prévia das parcelas calculados na tela
- Atualização automática do saldo em estoque e do custo médio ponderado dos produtos
- Geração do contas a pagar conforme a condição de pagamento escolhida

**Interface**
- Cadastro rápido em pop-up sem sair da tela (por exemplo, cadastrar uma marca de dentro do cadastro de produto)
- Tema claro e escuro, com a escolha salva no navegador

## Tecnologias

| Camada | Tecnologia |
|---|---|
| Back-end | C#, ASP.NET Core MVC, .NET 10 |
| Acesso a dados | Entity Framework Core 10 com Npgsql |
| Banco de dados | PostgreSQL |
| Front-end | Razor, Bootstrap 5, jQuery, Select2 |

## Arquitetura

A solução é organizada em camadas, cada uma em um projeto:

```
HotelSistema.slnx
├── Model   → Entidades (classes que representam as tabelas do banco)
├── Data    → HotelDbContext (Entity Framework Core)
├── BLL     → Regras de negócio (interfaces e services)
└── Web     → Controllers, ViewModels e Views (ASP.NET Core MVC)
```

- **Model** não depende de nenhum outro projeto.
- **Data** usa o Model para mapear as tabelas.
- **BLL** usa Data e Model e concentra as regras (validações, estoque, contas a pagar, transações).
- **Web** recebe as requisições, chama os services da BLL por meio das interfaces (injeção de dependência configurada no `Program.cs`) e monta as telas.

Fluxo de uma requisição: **Navegador → Controller → Service → DbContext → PostgreSQL**.

## Como executar

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL com o banco `HotelSistemaDB` e as tabelas do sistema criados

### Configurar a conexão com o banco
A senha do banco não fica no repositório. Configure a connection string com o *user-secrets* do .NET, dentro da pasta `Web`:

```bash
cd Web
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=HotelSistemaDB;Username=postgres;Password=SUA_SENHA"
```

### Rodar
Na pasta raiz do projeto:

```bash
dotnet run --project Web
```

Depois acesse `http://localhost:5097` no navegador.

Também é possível abrir o `HotelSistema.slnx` no Visual Studio e executar com o projeto `HotelSistema.Web` como projeto de inicialização.

## Autor

[VictorBastos777](https://github.com/VictorBastos777)

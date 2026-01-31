# 📋 Agenda de Tarefas – ASP.NET Core MVC

Aplicação web simples para agendamento de tarefas, desenvolvida com **ASP.NET Core MVC**, **C#**, **Entity Framework Core** e **Razor Views**.  
O projeto tem como objetivo demonstrar a implementação do padrão MVC com operações CRUD completas.

---

## ✨ Funcionalidades

- Criar tarefas com título, descrição e data de execução
- Listar tarefas ordenadas por data
- Editar tarefas existentes
- Marcar tarefas como finalizadas
- Excluir tarefas
- Controle de status (_Pendente_ / _Finalizada_)

---

## 🛠️ Tecnologias utilizadas

- .NET (ASP.NET Core MVC)
- C#
- Entity Framework Core
- Banco de dados InMemory
- Razor Views
- HTML5

---

## 🧩 Modelagem da entidade

A entidade **Tarefa** possui os seguintes campos:

- **Id** (Guid)
- **Titulo** (string)
- **Descricao** (string)
- **Data** (DateTime)
- **Status** (enum: _Pendente_, _Finalizada_)

---

## 📐 Padrões e boas práticas

- Arquitetura MVC
- Separação de responsabilidades
- Uso de `enum` para controle de status
- Validações básicas com _DataAnnotations_
- Uso de _Tag Helpers_ do Razor
- _Model Binding_ automático entre View e Controller

---

## ▶️ Execução do projeto

1. Certifique-se de ter o **.NET SDK** instalado.
2. Clone este repositório.
3. No diretório do projeto, execute:
   ```bash
   dotnet run
   ```
4. Acesse a aplicação no navegador pelo endereço exibido no terminal.

ℹ️ Observações

- O banco de dados utilizado é InMemory, portanto os dados são perdidos ao reiniciar a aplicação.

- O projeto foi desenvolvido com foco didático e pode ser facilmente estendido para uso com banco de dados relacionais.

# Girup — Visão do Produto

> **Status:** Rascunho • **Última atualização:** 2026-06-27
> **Nome do produto:** **Girup** (domínio `girup.com.br` livre em 2026-06-27 — registrar; marca INPI pendente de verificação)

---

## 1. Objetivo

Desenvolver um sistema **SaaS para gestão de pequenos comércios**, com foco inicial em **revendedoras de cosméticos** (Natura, Avon, Boticário, Eudora, Jequiti, etc.), permitindo controlar **compras, estoque, vendas, recebimentos e lucratividade** de forma simples e intuitiva.

O sistema deve ser **escalável** para atender outros segmentos:

- Lojas de roupas
- Papelarias
- Lojas de variedades
- Pequenos mercados
- Distribuidores
- Comércio em geral

---

## 2. Público-alvo

- Revendedoras de cosméticos
- Pequenos lojistas
- Microempreendedores (MEI)
- Empresas que hoje usam Excel ou controles manuais

---

## 3. Proposta de Valor

Permitir que o cliente saiba **exatamente**:

- O que possui em estoque
- O que vendeu
- Quanto lucrou
- Quem está devendo
- Quando precisa comprar novamente

**Tudo isso sem depender de planilhas.**

---

## 4. Arquitetura

| Camada | Tecnologias |
| --- | --- |
| **Backend** | .NET 10 · Clean Architecture · DDD · EF Core · FluentValidation · MediatR · JWT · Multi-Tenant |
| **Frontend** | React · Ant Design · TanStack Query |
| **Banco** | SQL Server |
| **Infra** | Docker · Docker Compose |

---

## 5. MVP

### 5.1 Infraestrutura

- Login
- JWT
- Multi-Tenant
- Controle de usuários
- Perfis de acesso
- Auditoria

### 5.2 Cadastros

**Produtos**

- Código
- Código de barras
- Nome
- Categoria
- Valor de custo
- Valor de venda
- Estoque mínimo
- Foto *(futuro)*

**Clientes**

- Nome
- CPF/CNPJ *(opcional)*
- Telefone
- WhatsApp
- E-mail

**Fornecedores**

- Nome
- CNPJ
- Contatos

---

## 6. Compras

Módulo responsável por registrar **toda entrada de mercadorias**. A principal forma de entrada é a **importação do XML da NF-e**.

### Fluxo

1. Upload do XML
2. Leitura da nota fiscal
3. Identificação dos produtos
4. Vinculação automática dos produtos cadastrados
5. Cadastro de novos produtos quando necessário
6. Confirmação da compra
7. Geração automática das movimentações de estoque

> O XML original fica armazenado para auditoria.

---

## 7. Estoque

Controle através de **movimentações**.

| Tipo | Descrição |
| --- | --- |
| Entrada | Compras, devoluções de cliente, ajustes positivos |
| Saída | Vendas, perdas, ajustes negativos |
| Ajuste | Correção manual de saldo (inventário) |

O **saldo é calculado pelas movimentações** (ledger).

---

## 8. Vendas

Cadastro de venda contendo:

- Cliente
- Produtos
- Quantidades
- Valor de venda
- Forma de pagamento

Ao **confirmar** a venda:

- Baixa automática do estoque
- Geração das contas a receber

---

## 9. Financeiro

### Contas a Receber

- Parcelas
- Recebimentos
- Valores em aberto
- Valores vencidos

---

## 10. Dashboard

**Indicadores principais**

- Faturamento do mês
- Lucro do mês
- Contas a receber
- Contas vencidas
- Valor do estoque
- Produtos abaixo do estoque mínimo

**Gráficos**

- Evolução das vendas
- Evolução do faturamento
- Entradas × Saídas
- Produtos mais vendidos
- Clientes que mais compram

---

## 11. Importação de XML (Obrigatória no MVP)

Um dos **principais diferenciais** do sistema.

Ao importar um XML:

- Compra criada automaticamente
- Produtos identificados
- Estoque atualizado
- Custos atualizados
- Histórico da nota armazenado

Caso um produto **não exista**:

- Permitir criar um novo, **ou**
- Vincular a um produto existente

---

## 12. Custos

Cada produto possui:

- **Último custo**
- **Custo médio**
- **Preço de venda**

> O preço de venda **não** é alterado automaticamente após uma importação de XML.
> O sistema **sugere** um novo preço com base na margem desejada.

---

## 13. Histórico

Manter histórico de:

- Custos
- Compras
- Vendas
- Movimentações de estoque

---

## 14. Recursos Futuros

- Catálogo online
- Integração WhatsApp
- Cobrança automática
- PIX
- Emissão de boletos
- Aplicativo PWA
- Dashboard avançado
- Integração com marketplaces
- Emissão de NF-e / NFC-e

---

## 15. Diferenciais

- Multi-Tenant desde o início
- Importação de XML como funcionalidade principal
- Interface simples
- Voltado para pequenos negócios
- Arquitetura moderna baseada em DDD
- Preparado para evolução como plataforma SaaS

---

## 16. Naming / Identidade

**Nome escolhido: Girup.**

Vem de **giro** (giro de estoque: comprar → vender → repor) + **up** (crescer). Curto, fácil de falar e digitar, liga ao coração do produto sem prender ao segmento de cosméticos.

Critérios atendidos:

- ✅ Representa o propósito (giro de estoque / lucratividade)
- ✅ Não limita ao segmento de cosméticos
- ✅ Não colide com marca de software conhecida
- ✅ Domínio `girup.com.br` livre em 2026-06-27

### Pendências da marca

- [ ] **Registrar** `girup.com.br` no Registro.br
- [ ] **Busca de marca no INPI** (`busca.inpi.gov.br`) — classes **NCL 9** (software) e **42** (serviços de TI)
- [ ] Avaliar registro de `.com` / variações defensivas

### Alternativas verificadas (caso necessário)

| Nome | `.com.br` em 2026-06-27 |
| --- | --- |
| Estokly | livre |
| Lucize | livre |
| Girolly | livre (risco baixo — produto suíço "Girolle") |

---
---

# Anexo — Análise Técnica e Lacunas

> Pontos que recomendo **decidir antes de codar**, porque impactam a modelagem e são caros de mudar depois.

## A. Multi-Tenancy — decisão estrutural

A escolha mais importante da arquitetura. Opções:

| Estratégia | Prós | Contras |
| --- | --- | --- |
| **Discriminador (`TenantId` em cada tabela)** | Simples, barato, 1 banco | Isolamento depende 100% do código (risco de vazamento entre tenants) |
| Schema por tenant | Bom isolamento | Migrations complexas em escala |
| Banco por tenant | Isolamento máximo | Custo/operacional alto para pequenos clientes |

**Recomendação para o MVP:** discriminador `TenantId` + **EF Core Global Query Filters** para forçar o filtro em toda query, evitando vazamento. Resolver o `TenantId` a partir do claim do JWT.

## B. Estoque como ledger (importante para os custos)

Como o **custo médio** depende da ordem das movimentações, o cálculo precisa ser determinístico:

- Custo médio ponderado recalculado **a cada entrada**:
  `novo_custo_médio = (saldo_qtd × custo_médio_atual + qtd_entrada × custo_entrada) / (saldo_qtd + qtd_entrada)`
- Saídas (vendas) **não** alteram o custo médio, apenas baixam quantidade.
- Gravar o custo médio "congelado" no momento de cada saída para calcular o lucro real da venda depois.

> Decisão: o lucro da venda usa o **custo médio vigente no momento da venda**, gravado na linha da venda.

## C. NF-e / XML — pontos que costumam dar trabalho

- **Unidade de medida diverge:** a nota pode vir em CX (caixa) e você vende em UN. Precisa de **fator de conversão** por produto/fornecedor.
- **Chave de vinculação:** casar por **GTIN/EAN** (`<cEAN>`); fallback para `cProd` do fornecedor; último recurso, nome.
- **Idempotência:** impedir importar o **mesmo XML duas vezes** (usar a chave de acesso de 44 dígitos como única).
- **Rateio de frete/desconto/IPI/ST** no custo: definir se o custo inclui esses valores (recomendado incluir, senão a margem fica errada).
- Tratar notas de **devolução** (entram como saída/estorno).

## D. Lacunas funcionais do MVP (sugestão de incluir)

- **Devolução** e **cancelamento de venda** (reabre estoque e estorna contas a receber).
- **Formas/condições de pagamento** como cadastro (à vista, parcelado Nx, prazo).
- **Contas a Pagar** — a compra via NF-e gera naturalmente uma conta a pagar ao fornecedor.
- **Numeração de venda** sequencial por tenant.
- **Soft delete** + auditoria (quem/quando) via interceptor do EF.

## E. Não-funcionais a definir

- **LGPD:** dados de clientes (CPF/telefone/e-mail) — política de retenção e exclusão.
- **Backup** do SQL Server e do storage de XMLs.
- **Storage dos XMLs:** sistema de arquivos vs. blob. Recomendo **MinIO** no Docker Compose para começar local.
- **Versionamento da API** e estratégia de migrations.
- **Seed inicial** de perfis de acesso e usuário admin por tenant.

## F. Sugestão de ordem de implementação (vertical slices)

1. Infra: auth + JWT + multi-tenant + usuários/perfis + auditoria
2. Cadastro de Produtos (base de tudo)
3. Estoque (movimentações + saldo + custo médio)
4. Importação de XML → Compras
5. Cadastro de Clientes
6. Vendas
7. Financeiro — Contas a Receber
8. Dashboard

> Cada slice entregue ponta-a-ponta (API + tela) para validar com usuário real cedo.

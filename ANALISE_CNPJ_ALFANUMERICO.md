# Análise de Impacto: CNPJ Alfanumérico

## Sumário Executivo

Este documento apresenta uma análise completa de todos os pontos do sistema que precisarão ser alterados para suportar a mudança do CNPJ de formato numérico para alfanumérico (com letras e números).

**Total de arquivos impactados: 100+**

---

## 1. MODELOS DE DADOS E ENTIDADES (41 arquivos)

### 1.1 Siatu - Pessoa (6 arquivos)

#### PessoaCDL
- **Arquivo**: `FEESC.Model/CDL/Siatu/PessoaCDL.cs`
- **Mapeamento**: `FEESC.Model/CDL/Siatu/PessoaCDL.hbm.xml`
- **Tabela**: `SIATUBLU.PESSOA`
- **Coluna**: `CPF_CNPJ`
- **Impacto**: Entidade principal de pessoa, campo privado `_cpfCnpj`

#### PessoaPfCDL (Pessoa Física)
- **Arquivo**: `FEESC.Model/CDL/Siatu/PessoaPfCDL.cs`
- **Mapeamento**: `FEESC.Model/CDL/Siatu/PessoaPfCDL.hbm.xml`
- **Tabela**: `SIATUBLU.PESSOA_PF`
- **Coluna**: `CPF_CNPJ`
- **Impacto**: Campo específico para pessoa física

#### PessoaPjCDL (Pessoa Jurídica)
- **Arquivo**: `FEESC.Model/CDL/Siatu/PessoaPjCDL.cs`
- **Mapeamento**: `FEESC.Model/CDL/Siatu/PessoaPjCDL.hbm.xml`
- **Tabela**: `SIATUBLU.PESSOA_PJ`
- **Coluna**: `CPF_CNPJ`
- **Impacto**: Campo específico para pessoa jurídica, também possui `CpfCnpjResponsavel` para responsável técnico

#### ViPessoaTodasCDL
- **Mapeamento**: `FEESC.Model/CDL/Siatu/ViPessoaTodasCDL.hbm.xml`
- **Colunas**:
  - `CPF_CNPJ` (campo sem formatação)
  - `CPF_CNPJ_FORMATADO` (campo com máscara)
- **Impacto**: View consolidada com CNPJ formatado e não formatado

### 1.2 Visa - Vigilância Sanitária (8 arquivos)

#### ViPessoaSiatuCDL
- **Arquivo**: `FEESC.Model/CDL/Visa/ViPessoaSiatuCDL.cs`
- **Mapeamento**: `FEESC.Model/CDL/Visa/ViPessoaSiatuCDL.hbm.xml`
- **Coluna**: `CPF_CNPJ`
- **Impacto**: View integrada Siatu-Visa

#### ViPessoaPfPjSiatuCDL
- **Arquivo**: `FEESC.Model/CDL/Visa/ViPessoaPfPjSiatuCDL.cs`
- **Mapeamento**: `FEESC.Model/CDL/Visa/ViPessoaPfPjSiatuCDL.hbm.xml`
- **Tabela**: `VI_PESSOA_PF_PJ_SIATU`
- **Colunas**:
  - `CPF_CNPJ` (campo original)
  - `CPF_CNPJ_PESQUISA` (campo sem máscara para buscas)
- **Impacto**: Campo crítico de pesquisa que atualmente assume apenas números

#### Processos (6 arquivos)
Todos os processos abaixo possuem campo `CPF_CNPJ`:

- **ProcessoDeferimentoCDL.hbm.xml** - Processos de deferimento
- **ProcessoVigSanitariaCDL.hbm.xml** - Processos de vigilância sanitária
- **ProcessoAguardandoRetornoCDL.hbm.xml** - Processos aguardando retorno
- **ProcessoComplementacaoCDL.hbm.xml** - Processos de complementação
- **ProcessoConfirmacaoDocCDL.hbm.xml** - Processos de confirmação de documentos
- **ViProcessoArquitetonicoCDL.hbm.xml** - Processos arquitetônicos
- **Impacto**: Todos os processos vinculados a CNPJ

### 1.3 IFe - Integração Fiscal (5 arquivos)

- **IfIndicacaoCreditoCDL.hbm.xml** - Indicação de crédito
- **IfDevolucaoCreditoCDL.hbm.xml** - Devolução de crédito
- **IfSimplesNacLogRetornoCDL.hbm.xml** - Log de retorno Simples Nacional
- **ViSimplesNacBaseCalcCDL.hbm.xml** - Base de cálculo Simples Nacional
- **ViCadastroIPTUProdamCDL.hbm.xml** - Cadastro IPTU Prodam
- **Coluna**: `CPF_CNPJ` em todos
- **Impacto**: Integrações fiscais com órgãos externos

### 1.4 ITBI - Imposto de Transmissão (2 arquivos)

- **ViItbiPessoaAdquirenteCDL.hbm.xml** - Pessoa adquirente
- **ViItbiPessoaTransmitenteCDL.hbm.xml** - Pessoa transmitente
- **Coluna**: `CPF_CNPJ`
- **Impacto**: Transmissão de bens imóveis

### 1.5 Faema - Fiscalização Ambiental (1 arquivo)

- **FmAcaoFiscalizacaoCDL.hbm.xml**
- **Colunas**:
  - `CPF_CNPJ_AUTUADO` - CNPJ do autuado
  - `CPF_CNPJ_NOTIFICADA` - CNPJ do notificado
- **Impacto**: Fiscalizações ambientais

### 1.6 Cartografia (1 arquivo)

- **CaReginSocioCDL.cs** - Registro de sócio
- **Impacto**: Campo de CNPJ em sócio

---

## 2. CAMADA DE NEGÓCIO - BLL (15+ arquivos)

### 2.1 ViPessoaPfPjSiatuBLL.cs (CRÍTICO)

**Arquivo**: `FEESC.Model/BLL/Visa/ViPessoaPfPjSiatuBLL.cs`

#### Métodos de Busca por CNPJ (linhas 60-200):
- `SelectByCPFAtivo(string cpf)` - Linha 60
- `SelectByCNPJ(string CNPJ)` - Linha 103
- `SelectByCPF(string cpf)` - Linha 115
- `SelectByCNPJObj(string CNPJ)` - Linha 179
- `SelectByCPFObj(string cpf)` - Linha 194
- `SelectByCPFCNPJAtivos(string CpfCnpj)` - Linha 138
- `RetornaPessoaCpfCnpj(string CpfCnpj)` - Linha 89
- `RetornaPessoasAtivasPorCpfCnpj(string CpfCnpj, string Cmc)` - Linha 156

**Impacto**: Todos os métodos fazem busca no campo `CpfCnpjPesquisa` que assume apenas números

#### Métodos de Inserção (linhas 326-616):
- `InseriPessoa(bool insercao, int PidPessoa, string Pcpf, string Pcnpj, ...)` - Linha 326
- `InsertPessoaBlumenau(...)` - Linha 357
- `inserePessoaJuridicaContribuinte(...)` - Linha 574

**Impacto**: Lógica de inserção que valida se é CPF ou CNPJ

### 2.2 Outros BLLs de Pessoa

- **PessoaBLL.cs** - Camada de negócio principal para pessoas
- **ViPessoaFisicaSiatuBLL.cs** - Lógica para pessoa física
- **ViPessoaTodasBLL.cs** - Lógica consolidada para todas as pessoas

### 2.3 Praça Empreendedor (2 arquivos)

- **BcAnaliseDocumentacaoBLL.cs** (linhas 107-233)
  - **Padrão**: `cnpj.Replace(".", "").Replace("/", "").Replace("-", "")`
  - **Impacto**: Remove máscara assumindo formato numérico

- **BcBoletimInformacaoBLL.cs** (linha 66)
  - **Impacto**: Remoção de máscara para busca SQL

### 2.4 SRL - Licenciamento

- **UnidadeAvaliacaoPessoaBLL.cs** (linha 17)
  - **SQL**: `formatacpf_cnpj(pjc.cpf_cnpj)`
  - **Impacto**: Usa função Oracle de formatação

### 2.5 Outros BLLs

- **ViPessoaFisicaSiatuBLL.cs** - Seleciona `CPF_CNPJ` e `CPF_CNPJ_PESQUISA`
- **LancamentoBLL.cs** - Seleciona `PESS.CPF_CNPJ`
- **ViSimplesNacBaseCalcBLL.cs** - Seleciona `VI.CPF_CNPJ`

---

## 3. MÁSCARAS E FORMATAÇÃO (CRÍTICO)

### 3.1 Função de Banco de Dados (Oracle)

**Função**: `formatacpf_cnpj()`

**Arquivos que usam (24+)**:
- `Controllers/PESSOA_VISA.xml` (linhas 15-18)
- `Controllers/PESSOA_VISA_PORTAL.xml`
- `Controllers/PALESTRA_COLABORADOR.xml`
- `Controllers/CARTEIRA_SAUDE_PESSOA.xml`
- `Controllers/RECEITA_LIBERACAO.xml`
- E outros 19+ arquivos de controller XML

**Lógica atual**:
- Se 11 caracteres: formata como CPF (999.999.999-99)
- Se 14 caracteres: formata como CNPJ (99.999.999/9999-99)

**Impacto**: Função precisará ser adaptada para CNPJ alfanumérico

### 3.2 Remoção de Máscara em C# (15+ arquivos)

#### Padrão 1: Replace múltiplo (12 arquivos)
```csharp
cpfCnpj.Replace(".", "").Replace("-", "").Replace("/", "").Replace(" ", "")
```

**Arquivos**:
- `FEESC.View/Siatu/Pesquisa/UcPesquisaPessoa.ascx.cs` (linha 208)
- `FEESC.View/Siatu/Pesquisa/UcPesquisaPessoaFAEMA.ascx` (linhas 208, 320)
- `FEESC.Web.App/Pages/Fiscalizacao/AutoInfracao.aspx.cs` (linha 250)
- `FEESC.Web.App/Pages/Fiscalizacao/AutoIntimacao.aspx.cs` (linha 342)
- `FEESC.Web.App/Pages/Administrativo/ControleProcesso.aspx.cs` (linha 179)
- `FEESC.Model/BLL/PracaEmpreendedor/BcAnaliseDocumentacaoBLL.cs` (linhas 107-233)
- `FEESC.Model/BLL/PracaEmpreendedor/BcBoletimInformacaoBLL.cs` (linha 66)
- E outros

**Impacto**: Código assume que após remover caracteres especiais, sobram apenas números

#### Padrão 2: Regex (2 arquivos)
```csharp
Regex.Replace(cpf, "(\\.|-)", "")
```

**Arquivos**:
- `FEESC.Web.App/Pages/Afe/Afe.aspx.cs` (linha 269)

**Impacto**: Remove apenas pontos e hífens via regex

---

## 4. PÁGINAS WEB E FORMULÁRIOS (20+ arquivos)

### 4.1 User Controls - Siatu

- **UcPesquisaPessoa.ascx** + .cs
  - **Campo**: `eCpfCnpj`
  - **Linha de remoção de máscara**: 208
  - **Impacto**: Controle de pesquisa principal de pessoa

- **UcPesquisaPessoaFAEMA.ascx** + .cs
  - **Linhas de remoção de máscara**: 208, 320
  - **Impacto**: Pesquisa de pessoa para FAEMA

- **UcSelecaoPessoa.ascx**
  - **Impacto**: Seleção de pessoa com CNPJ

- **UcPessoa.ascx**
  - **Impacto**: Controle de seleção de pessoa

### 4.2 User Controls - Outros Módulos

- **FEESC.View/IFe/UcSelecaoPessoa.ascx** - Seleção de pessoa para IFe
- **FEESC.View/Cartografia/Selecao/Consultas/Estabelecer/UcSelecaoSefaz.ascx** - Seleção Sefaz

### 4.3 Páginas ASP.NET

- **Pages/Fiscalizacao/AutoInfracao.aspx.cs** (linha 250)
  - **Campo**: `txtCpfCnpj`
  - **Impacto**: Auto de infração

- **Pages/Fiscalizacao/AutoIntimacao.aspx.cs** (linha 342)
  - **Campo**: `txtCpfCnpj`
  - **Impacto**: Auto de intimação

- **Pages/Administrativo/ControleProcesso.aspx.cs** (linha 179)
  - **Campo**: `tbCpf`
  - **Impacto**: Controle de processo

- **Pages/Autos/ConsultaAutos.aspx.cs** (linha 107)
  - **Impacto**: Consulta de autos por CNPJ

- **Pages/EmitirProcesso/EmissaoPesquisa.aspx**
  - **Impacto**: Pesquisa de emissão de processo

- **Pages/Analise/AnalisePesquisa.aspx**
  - **Impacto**: Pesquisa de análise

- **Pages/Afe/Afe.aspx.cs** (linha 269)
  - **Impacto**: AFE (Autorização de Funcionamento de Empresa)

---

## 5. WEB SERVICES E INTEGRAÇÕES (3 arquivos)

### 5.1 Web Service de Pessoa

- **FEESC.WSPessoa/PessoaService.asmx.cs** (linha 41)
  - **DTO**: `public string Cpf_cnpj { get; set; }`
  - **Linha de uso**: 187
  - **Impacto**: Serviço exposto que recebe/retorna CNPJ

### 5.2 Service References

- **FEESC.Web.App/Service References/AnaliseDocumentosVisa/Reference.cs**
  - **Impacto**: Referência de serviço para análise de documentos

### 5.3 ServicoVisa

- **ServicoSiatuWeb/WSVisa/ServicoVisa/ServicoVisa/AnaliseDocumentacao.cs**
  - **Seleções em múltiplas linhas**: 33, 72, 110, 148, 186, 250, 286, 321, 356, 391, 452, 488, 523, 558, 593, 663, 706, 748, 790, 832
  - **Campo SQL**: `p.cpf_cnpj`
  - **Impacto**: Múltiplas queries de análise de documentação

---

## 6. RELATÓRIOS (5+ arquivos)

### 6.1 Crystal Reports

- **FEESC.Report/Visa/Receituario/ReceitaLiberacaoSegundaVia.cs**
  - **Impacto**: Exibição de CNPJ em receita de liberação

- **FEESC.Report/Visa/CertificadoInexigibilidade/CertificadoInexigibilidade_SemCNAE.cs**
  - **Impacto**: Certificado com CNPJ

- **FEESC.Report/Siatu/Boleto/InformacoesBoleto.cs**
  - **Impacto**: Informações de boleto com CNPJ

### 6.2 RDLC Reports

- **Reports/LIBERACAO_NOTIFICACAO.rdlc**
- **Reports/LIBERACAO_NOTIFICACAO_REDE.rdlc**
  - **Impacto**: Formatação de CNPJ em relatórios

---

## 7. CONTROLLERS XML (24+ arquivos)

Todos os arquivos abaixo usam a função `formatacpf_cnpj()`:

- `Controllers/PESSOA_VISA.xml`
- `Controllers/PESSOA_VISA_PORTAL.xml`
- `Controllers/PALESTRA_COLABORADOR.xml`
- `Controllers/CARTEIRA_SAUDE_PESSOA.xml`
- `Controllers/RECEITA_LIBERACAO.xml`
- E outros 19+ arquivos de controller

**Impacto**: Formatação de CNPJ para exibição em grids e listas

---

## 8. CAMPO CRÍTICO: CPF_CNPJ_PESQUISA

### Descrição
Campo separado e específico para buscas sem máscara, que atualmente armazena APENAS NÚMEROS.

### Arquivos que usam (18 arquivos)

- **ViPessoaPfPjSiatuCDL.cs** e **.hbm.xml**
- **ViPessoaPfPjSiatuBLL.cs** - Todos os métodos de busca
- E outros 15+ arquivos

### Padrão de uso
```sql
WHERE pes.cpf_cnpj_pesquisa = '99999999999999'
```

### Impacto
Este campo é usado em:
- Índices de banco de dados (performance)
- Comparações exatas
- Buscas rápidas
- Queries de integração

**ATENÇÃO**: Com CNPJ alfanumérico, este campo precisará armazenar letras também.

---

## 9. PADRÕES DE CÓDIGO IDENTIFICADOS

### Padrão 1: Remoção de Máscara Completa
```csharp
string cnpjLimpo = cnpj.Replace(".", "")
                       .Replace("-", "")
                       .Replace("/", "")
                       .Replace(" ", "");
```
**Ocorrências**: 12+ arquivos
**Assumição**: Após remover caracteres especiais, sobram apenas números

### Padrão 2: Remoção via Regex
```csharp
string cnpjLimpo = Regex.Replace(cnpj, "(\\.|-)", "");
```
**Ocorrências**: 2 arquivos
**Assumição**: Remove apenas pontos e hífens

### Padrão 3: Formatação no Banco
```sql
SELECT formatacpf_cnpj(CPF_CNPJ) as CPF_CNPJ_FORMATADO
```
**Ocorrências**: 24+ arquivos
**Assumição**: Função conhece formato de 11 (CPF) e 14 (CNPJ) dígitos numéricos

### Padrão 4: Busca por Campo Limpo
```sql
WHERE CPF_CNPJ_PESQUISA = :parametro
```
**Ocorrências**: 18+ arquivos
**Assumição**: Campo contém apenas números

---

## 10. RESUMO QUANTITATIVO

| Categoria | Quantidade |
|-----------|------------|
| **Modelos e Entidades (CDL)** | 41 arquivos |
| **Camada de Negócio (BLL)** | 15+ arquivos |
| **Páginas e User Controls** | 20+ arquivos |
| **Web Services** | 3 arquivos |
| **Relatórios** | 5+ arquivos |
| **Controllers XML** | 24+ arquivos |
| **Queries SQL diretas** | 12+ ocorrências |
| **Formatação via função Oracle** | 24+ ocorrências |
| **Remoção de máscara em C#** | 15+ ocorrências |
| **Campo CpfCnpjPesquisa** | 18 arquivos |
| **TOTAL DE ARQUIVOS** | **100+** |

---

## 11. PONTOS CRÍTICOS PARA MUDANÇA ALFANUMÉRICA

### 11.1 Banco de Dados
- [ ] **Função `formatacpf_cnpj()`**: Adaptar para CNPJ alfanumérico
- [ ] **Campo `CPF_CNPJ_PESQUISA`**: Aceitar letras e números
- [ ] **Índices**: Revisar performance de índices alfanuméricos
- [ ] **Tipo de dados**: Confirmar que VARCHAR comporta letras

### 11.2 Validações
- [ ] **Tamanho**: Revisar validações de comprimento (11 ou 14)
- [ ] **Caracteres**: Aceitar letras além de números
- [ ] **Regex**: Atualizar expressões regulares

### 11.3 Máscaras e Formatação
- [ ] **Formato**: Definir novo padrão de máscara (ex: XX.XXX.XXX/XXXX-XX)
- [ ] **JavaScript**: Atualizar máscaras de entrada nos formulários
- [ ] **C#**: Atualizar métodos de formatação
- [ ] **Oracle**: Atualizar função `formatacpf_cnpj()`

### 11.4 Remoção de Máscara
- [ ] **Replace**: Garantir que remove apenas caracteres especiais, mantendo letras e números
- [ ] **Regex**: Atualizar expressões para manter alfanuméricos
- [ ] **Normalização**: Definir se letras serão maiúsculas/minúsculas

### 11.5 Comparações
- [ ] **Case-sensitive**: Definir se busca será sensível a maiúsculas/minúsculas
- [ ] **Normalização**: Padronizar formato antes de comparar
- [ ] **Performance**: Testar impacto em queries

### 11.6 Integrações
- [ ] **Web Services**: Atualizar contratos de serviços
- [ ] **APIs externas**: Verificar compatibilidade
- [ ] **Órgãos governamentais**: Confirmar formato aceito

### 11.7 Interface
- [ ] **Inputs**: Atualizar máscaras de entrada
- [ ] **Validação client-side**: JavaScript/jQuery
- [ ] **Mensagens**: Atualizar mensagens de erro
- [ ] **Placeholders**: Atualizar exemplos exibidos

### 11.8 Relatórios
- [ ] **Crystal Reports**: Ajustar formatação
- [ ] **RDLC**: Ajustar expressões de formatação
- [ ] **Exportação**: Validar formatos de exportação (Excel, PDF)

---

## 12. MÓDULOS AFETADOS

### 12.1 SIATU (Sistema Integrado de Administração Tributária e Urbanística)
- Cadastro de Pessoas
- Pessoa Física
- Pessoa Jurídica
- Pesquisa de Pessoas
- Lançamentos

### 12.2 VISA (Vigilância Sanitária)
- Processos de Vigilância
- Deferimento
- Complementação
- Confirmação de Documentos
- Liberações
- Receituário

### 12.3 IFe (Integração Fiscal Eletrônica)
- Simples Nacional
- Indicação de Crédito
- Devolução de Crédito
- Cadastro IPTU

### 12.4 ITBI (Imposto de Transmissão de Bens Imóveis)
- Adquirente
- Transmitente

### 12.5 FAEMA (Fiscalização Ambiental)
- Ação de Fiscalização
- Autuações
- Notificações

### 12.6 Praça do Empreendedor
- Análise de Documentação
- Boletim de Informação

### 12.7 Cartografia
- Registro de Sócios

### 12.8 SRL (Sistema de Registro de Licença)
- Unidade de Avaliação

### 12.9 Administrativo
- Controle de Processos
- Autos de Infração
- Autos de Intimação

---

## 13. RECOMENDAÇÕES

### 13.1 Prioridade Alta
1. Atualizar função `formatacpf_cnpj()` no Oracle
2. Modificar campo `CPF_CNPJ_PESQUISA` para aceitar alfanumérico
3. Revisar todos os métodos de busca em `ViPessoaPfPjSiatuBLL.cs`
4. Atualizar máscaras de entrada em todos os formulários

### 13.2 Prioridade Média
1. Atualizar validações de tamanho e formato
2. Revisar queries SQL que usam comparação de CNPJ
3. Atualizar relatórios
4. Testar integrações com serviços externos

### 13.3 Prioridade Baixa
1. Atualizar mensagens de erro e help text
2. Revisar documentação
3. Atualizar exemplos e placeholders

### 13.4 Testes Necessários
- [ ] Teste de inserção de CNPJ alfanumérico
- [ ] Teste de busca por CNPJ alfanumérico
- [ ] Teste de formatação em relatórios
- [ ] Teste de validação em formulários
- [ ] Teste de integrações externas
- [ ] Teste de performance em queries
- [ ] Teste de migração de dados existentes

---

## 14. CONSIDERAÇÕES FINAIS

A mudança de CNPJ numérico para alfanumérico é uma alteração estrutural significativa que afeta:

- **Mais de 100 arquivos** de código
- **41 entidades** de dados
- **Múltiplas camadas** da aplicação (dados, negócio, apresentação)
- **Diversos módulos** do sistema
- **Integrações externas** com órgãos governamentais

É fundamental realizar:
1. **Análise detalhada** de cada arquivo mencionado
2. **Planejamento de migração** de dados existentes
3. **Testes extensivos** em ambiente de homologação
4. **Validação com órgãos governamentais** sobre o novo formato
5. **Comunicação com usuários** sobre as mudanças

---

**Documento gerado em**: 2025-11-19
**Versão**: 1.0
**Status**: Análise Completa

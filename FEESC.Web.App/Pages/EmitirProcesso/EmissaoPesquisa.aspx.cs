using DevExpress.Export;
using DevExpress.Web;
using DevExpress.XtraPrinting;
using FEESC.Framework;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Visa;
using Visa.Pages.Generico;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;




namespace Visa.Pages.EmitirProcesso
{
    public partial class EmissaoPesquisa : System.Web.UI.Page
    {
        public ASPxFormLayout FlFiltro { get; set; }
        public ASPxTextBox TxtProcessoString { get; set; }
        public ASPxTextBox TxtCmc { get; set; }
        public ASPxRadioButtonList RblSituacao { get; set; }
        public ASPxCheckBox CbProcPagos { get; set; }
        public ASPxCheckBox CbProcEmAberto { get; set; }
        public ASPxCheckBox CbSemEmail { get; set; }

        public ASPxDropDownEdit CbTipoProcesso { get; set; }
        public ASPxListBox ListTipoProcesso { get; set; }

        private delegate void MontaSelects();

        protected void Page_Load(object sender, EventArgs e)
        {
            //callbackPanelNovosValores.JSProperties["cpExecutar"] = "";

            var callbackId = Page.Request.Params["__CALLBACKID"];
            bool isCallbackGrid = IsCallback && !string.IsNullOrEmpty(callbackId) && callbackId.Contains("$gvProcessos");

            if (isCallbackGrid || IsPostBack)
            {
                DefineFiltros();

                FsqlProcesso.SelectCommand = MontaSql();

                gvProcessos.DataBind();
            }
        }

        private void DefineFiltros()
        {
            this.FlFiltro = nvOpcoesEmissao.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            RblSituacao = FlFiltro.FindControl("rblSituacao") as ASPxRadioButtonList;
            CbProcPagos = FlFiltro.FindControl("cbProcPagos") as ASPxCheckBox;
            CbProcEmAberto = FlFiltro.FindControl("cbProcEmAberto") as ASPxCheckBox;
            CbSemEmail = FlFiltro.FindControl("cbSemEmail") as ASPxCheckBox;
            CbTipoProcesso = FlFiltro.FindControl("cbTipoProcesso") as ASPxDropDownEdit;
            ListTipoProcesso = CbTipoProcesso.FindControl("listTipoProcesso") as ASPxListBox;

            //FILTRO POR PROCESSO
            TxtProcessoString = FlFiltro.FindControl("txtProcessoString") as ASPxTextBox;
            TxtCmc = FlFiltro.FindControl("txtCmc") as ASPxTextBox;
        }

        string SegundaVia(int situacao, bool semEmail) // semEmail = corresponde ao checkbox checado ou nao.s
        {
            string colunaEmailPessoa = ColunaEmailPessoa();
            var ligacaoDeControle = LigacaoDeControle(situacao);

            var sqlSegundaVia = situacao >= 1 ?
               @"
                UNION
                ------ SEGUNDA VIA" +
                SelectComumParaTodos() +
                @"        
                decode(alvara.id,
                    null,
                    'Segunda via de licença de transporte',
                    'Segunda via de alvará sanitário') tipo_processo,
                decode(alvara.id,
                    null,
                    102,
                    123) id_tipo_processo,
                seg.data_emissao data_emissao,
                nvl(alvara.data_validade, licenca.data_validade) data_validade,
                " + (semEmail ? colunaEmailPessoa : "") + @"
                null veiculo_placa
                FROM vs_solicitacao_segunda_via seg
                LEFT JOIN vs_alvara_sanitario alvara
                    ON alvara.id_processo = seg.id_processo_original
                LEFT JOIN vs_licenca_transporte licenca
                    ON licenca.id_processo = seg.id_processo_original
                INNER JOIN siatublu.pessoa p
                    ON (p.id_pessoa = alvara.id_pessoa or p.id_pessoa = licenca.id_pessoa)
                INNER JOIN siatublu.processo pro
                    ON pro.id_processo = seg.id_processo
                INNER JOIN SIATUBLU.VI_PESSOA_TODAS pt
                    ON pt.ID_PESSOA = p.id_pessoa
                " + ligacaoDeControle + @" join vs_controle_entrega_alvara controle
                    ON controle.id_processo = seg.id_processo
                WHERE seg.id_processo_original is not null
                AND (alvara.ativo = 'S' or licenca.ativo = 'S')
                " + DefinePesquisaSituacao(situacao) + @"
                " + DefinePesquisaLancamentosEmAberto(CbProcEmAberto.Checked) + @"
                " + DefinePesquisaControleDataRetirada(situacao) : "";

            return sqlSegundaVia;
        }

        string DefinePesquisaSituacao(int situacao)
        {
            var resultado = "";

            switch (situacao)
            {
                case 0:
                    resultado = "and seg.data_emissao is null"; // //Aguardando Deferimento do Setor Administrativo
                    break;
                case 1:
                    resultado = "and seg.data_emissao is null"; //Aguardando Emissão
                    break;
                case 2:
                    resultado = "and seg.data_emissao is not null"; //Aguardando Assinatura
                    break;
                case 3:
                    resultado = "and seg.data_emissao is not null";// Aguardando Retirada
                    break;
                case 4:
                    resultado = "";//Todos
                    break;
            }

            return resultado;

        }

        string DefinePesquisaControleDataRetirada(int situacao)
        {
            var andSituacao = "";

            switch (situacao)
            {
                case 0:
                case 1: andSituacao = @" AND controle.data_assinatura is null
                    AND controle.data_retirada is null ";
                    break;
                case 2: andSituacao = @" AND controle.data_assinatura is null
                    AND controle.data_retirada is null ";
                    break;
                case 3: andSituacao = @" AND controle.data_assinatura is not null
                    AND controle.data_retirada is null ";
                    break;
                case 4: andSituacao = "";
                    break;
            }

            return andSituacao;
        }

        string DefinePesquisaSomentePagos(bool processosPagos) //processosPagos refere-se ao cbProcPagos checados ou não
        {
            return processosPagos ? @" and not exists(
                                       select 1 from siatublu.lancamento g
                                       where g.id_processo = pro.id_processo
                                       and g.id_lancamento_situacao = 1) " : "";
        }

        string DefinePesquisaLancamentosEmAberto(bool processosEmAberto) //processosPagos refere-se ao CbProcEmAberto checados ou não
        {
            return processosEmAberto ? @" and exists(
                                       select 1 from siatublu.lancamento g
                                       where g.id_processo = pro.id_processo
                                       and g.id_lancamento_situacao_motivo = 1) " : "";
        }

        string LigacaoDeControle(int situacao)
        {
            //return  Convert.ToInt32(rblSituacao.Value) > 1 ? "inner" : "left";

            var res = string.Empty;

            switch (situacao)
            {
                case 0: res = "LEFT";
                    break;
                case 1:
                    res = "LEFT";
                    break;
                case 2:
                    res = "INNER";
                    break;
                case 3:
                    res = "INNER";
                    break;
                case 4:
                    res = "LEFT";
                    break;
            }

            return res;

        }

        string ColunaEmailPessoa()
        {
            return @" case p.pessoa_tipo
                 when 1 then
                  (select pf.email
                     from siatublu.pessoa_pf pf
                    where pf.id_pessoa_pf = p.id_pessoa)
                 when 2 then
                  (select pj.email
                     from siatublu.pessoa_pj pj
                    where pj.id_pessoa_pj = p.id_pessoa)
                 when 3 then
                  (select pfc.email || ';' ||
                          (select case pesCont.pessoa_tipo
                                    when 1 then
                                     (select pff.email
                                        from siatublu.pessoa_pf pff
                                       where pff.id_pessoa_pf = pesCont.id_pessoa)
                                    when 2 then
                                     (select pjj.email
                                        from siatublu.pessoa_pj pjj
                                       where pjj.id_pessoa_pj = pesCont.id_pessoa)
                                    when 3 then
                                     (select pfcc.email
                                        from siatublu.pessoa_pf_contribuinte pfcc
                                       where pfcc.id_pessoa_pf_contribuinte =
                                             pesCont.id_pessoa)
                                    when 4 then
                                     (select pjcc.email
                                        from siatublu.pessoa_pj_contribuinte pjcc
                                       where pjcc.id_pessoa_pj_contribuinte =
                                             pesCont.id_pessoa)
                                  end email
                             from siatublu.pessoa pesCont
                             where pesCont.Id_Pessoa = pfc.id_pessoa_contador)
                     from siatublu.pessoa_pf_contribuinte pfc
                    where pfc.id_pessoa_pf_contribuinte = p.id_pessoa)
                 when 4 then
                  (select pjc.email || ';' ||
                          (select case pesCont.pessoa_tipo
                                    when 1 then
                                     (select pff.email
                                        from siatublu.pessoa_pf pff
                                       where pff.id_pessoa_pf = pesCont.id_pessoa)
                                    when 2 then
                                     (select pjj.email
                                        from siatublu.pessoa_pj pjj
                                       where pjj.id_pessoa_pj = pesCont.id_pessoa)
                                    when 3 then
                                     (select pfcc.email
                                        from siatublu.pessoa_pf_contribuinte pfcc
                                       where pfcc.id_pessoa_pf_contribuinte =
                                             pesCont.id_pessoa)
                                    when 4 then
                                     (select pjcc.email
                                        from siatublu.pessoa_pj_contribuinte pjcc
                                       where pjcc.id_pessoa_pj_contribuinte =
                                             pesCont.id_pessoa)
                                  end email
                             from siatublu.pessoa pesCont
                             where pesCont.Id_Pessoa = pjc.id_pessoa_contador)
                     from siatublu.pessoa_pj_contribuinte pjc
                    where pjc.id_pessoa_pj_contribuinte = p.id_pessoa)
               end email, ";
        }

        string SelectComumParaTodos()
        {
            var selectFrom = @"
            SELECT pro.id_processo,
                p.id_pessoa,
                pro.numero || '/' || pro.exercicio processo,
                p.nome pessoa_nome,
                p.cpf_cnpj,
                p.cmc cmc,
                pt.telefone telefone,
                pt.EMAIL email,";
            return selectFrom;
        }

        public string Union(string tipoSelecionado, IList<string> selecionados)
        {
            var union = string.Empty;

            if (selecionados.Count > 0)
            {
                foreach (var item in selecionados.Reverse())
                {
                    if (Convert.ToInt32(item) < Convert.ToInt32(tipoSelecionado))
                    {
                        union = @"
                        UNION";
                    }
                }
            }

            return union;
        }

        string MontaSql()
        {
            string condicaoProcesso = string.IsNullOrEmpty(TxtProcessoString.Text) ? string.Empty : " and processo = '" + TxtProcessoString.Text.Trim() + "'";
            string condicaoCmc = string.IsNullOrEmpty(TxtCmc.Text) ? string.Empty : " and cmc = '" + TxtCmc.Text.Trim() + "'";
            string andSemEmail = " and (email is null or email = '') ";
            var selecionados = TiposProcessosSelecionados(TxtProcessoString.Text.Trim());

            var selecionaAlvaras = selecionados.Contains("1") ? SelectAlvaras(string.Empty) : string.Empty; // se estiver selecionado no combo tipo processo monta a string de select
            var selecionaInclusaoRT = selecionados.Contains("2") ? SelectInclusaoDeRT(Union("2", selecionados)) : string.Empty;
            var selecionaInclusaoAtividade = selecionados.Contains("3") ? SelectInclusaoDeAtividade(Union("3", selecionados)) : string.Empty;
            var selecionaBaixaRT = selecionados.Contains("4") ? SelectBaixaDeRT(Union("4", selecionados)) : string.Empty;
            var selecionaLicencas = selecionados.Contains("5") ? SelectLicencas(Union("5", selecionados)) : string.Empty;
            var segundaVia = string.Empty;
            if (Convert.ToInt32(RblSituacao.Value) > 0)
                segundaVia = SegundaVia(Convert.ToInt32(RblSituacao.Value), CbSemEmail.Checked);

            string sql = string.Format(
                                @"SELECT * FROM (
                                           {0}{1}{2}{3}{4}{5}
                                ) WHERE 1 = 1",
                                selecionaAlvaras,
                                selecionaInclusaoRT,
                                selecionaInclusaoAtividade,
                                selecionaBaixaRT,
                                selecionaLicencas,
                                segundaVia);

            sql += condicaoProcesso + condicaoCmc + (CbSemEmail.Checked ? andSemEmail : "");

            return sql;
        }

        string SelectAlvaras(string union)
        {
            return union +
            @"
            ------ ALVARÁS" +
            SelectComumParaTodos() +
            @"  
                tp.Nome tipo_processo,
                tp.id id_tipo_processo,
                alvara.data_emissao data_emissao,
                alvara.data_validade data_validade,
                " + (CbSemEmail.Checked ? ColunaEmailPessoa() : "") +
            @"null veiculo_placa 
            FROM vs_fiscalizacao vfisc
            INNER JOIN vs_alvara_sanitario vas
                ON vas.id_processo = vfisc.id_processo
            INNER JOIN siatublu.pessoa p
                ON p.id_pessoa = vas.id_pessoa
            INNER JOIN vs_tipo_processo tp
                ON tp.id = vas.id_tipo_processo " +
            CondicaoSQL(Convert.ToInt32(RblSituacao.Value), TipoSelect.SelectAlvara);

        }

        string SelectInclusaoDeRT(string union)
        {
            return union +
            @"
            ------ INCLUSÃO DE RT" +
            SelectComumParaTodos() +
            @"  
                'Inclusão de responsável técnico' tipo_processo,
                10 id_tipo_processo,
                vai.data_emissao data_emissao,
                alvara.data_validade data_validade,
                " + (CbSemEmail.Checked ? ColunaEmailPessoa() : "") +
            @"null veiculo_placa
            FROM vs_fiscalizacao vfisc
            INNER JOIN vs_alvara_sanit_inc_rt vai
                ON vai.id_processo = vfisc.id_processo
            INNER JOIN vs_alvara_sanitario vas
                ON vas.id = vai.id_alvara_sanitario
            INNER JOIN siatublu.pessoa p
                ON p.id_pessoa = vas.id_pessoa " +
            CondicaoSQL(Convert.ToInt32(RblSituacao.Value), TipoSelect.SelectInclusaoDeRT);
        }

        string SelectInclusaoDeAtividade(string union)
        {
            return union +
            @"
            ------ INCLUSÃO DE ATIVIDADE" +
            SelectComumParaTodos() +
            @"  'Inclusão de atividade' tipo_processo,
                61 id_tipo_processo,
                inc.data_emissao data_emissao,
                alvara.data_validade data_validade,
                " + (CbSemEmail.Checked ? ColunaEmailPessoa() : "") +
            @"null veiculo_placa
            FROM vs_fiscalizacao vfisc
            INNER JOIN vs_alvara_inclusao_atividade inc
                ON inc.id_processo = vfisc.id_processo
            INNER JOIN vs_alvara_sanitario vas
                ON vas.id_processo = inc.id_processo_original
            INNER JOIN siatublu.pessoa p
                ON p.id_pessoa = vas.id_pessoa" +
            CondicaoSQL(Convert.ToInt32(RblSituacao.Value), TipoSelect.SelectInclusaoDeAtividade);
        }

        string SelectBaixaDeRT(string union)
        {
            return union +
            @"
            ------ BAIXA DE RT" +
            SelectComumParaTodos() +
            @"  'Baixa de responsável técnico' tipo_processo,
                42 id_tipo_processo,
                vab.data_emissao data_emissao,
                alvara.data_validade data_validade,
                " + (CbSemEmail.Checked ? ColunaEmailPessoa() : "") +
            @"null veiculo_placa
            FROM vs_fiscalizacao vfisc
            INNER JOIN vs_alvara_sanit_baixa_rt vab
            ON vab.id_processo = vfisc.id_processo
            INNER JOIN vs_alvara_sanitario vas
            ON vas.id = vab.id_alvara_sanitario
            INNER JOIN siatublu.pessoa p
            ON p.id_pessoa = vas.id_pessoa" +
            CondicaoSQL(Convert.ToInt32(RblSituacao.Value), TipoSelect.SelectBaixaDeRT);
        }

        string SelectLicencas(string union)
        {
            return union +
            @"
            ------ LICENÇAS DE TRANSPORTE" +
            SelectComumParaTodos() +
            @"  tp.Nome tipo_processo,
                tp.id id_tipo_processo,
                licenca.data_emissao data_emissao,
                licenca.data_validade data_validade,
                " + (CbSemEmail.Checked ? ColunaEmailPessoa() : "") +
            @"licenca.placa veiculo_placa
            FROM vs_fiscalizacao vfisc
            INNER JOIN vs_licenca_transporte vas
                ON vas.id_processo = vfisc.id_processo
            INNER JOIN siatublu.pessoa p
                ON p.id_pessoa = vas.id_pessoa
            INNER JOIN vs_tipo_processo tp
                ON tp.id = vas.id_tipo_processo " +
            CondicaoSQL(Convert.ToInt32(RblSituacao.Value), TipoSelect.SelectLicencas);
        }

        string CondicaoSQL(int situacao, TipoSelect tipoSelect)
        {
            int statusFisc = situacao > 0 ? 2 : 1;
            var dataEmissao = "";
            var somenteAtivos = string.Empty;

            switch (tipoSelect)
            {
                case TipoSelect.SelectAlvara:
                    dataEmissao = situacao > 1 ? " AND alvara.data_emissao IS NOT NULL " : " AND alvara.data_emissao IS NULL ";
                    somenteAtivos = " AND alvara.ativo = 'S' ";
                    break;

                case TipoSelect.SelectInclusaoDeRT:

                    dataEmissao = situacao > 1 ? " AND vai.data_emissao IS NOT NULL " : " AND vai.data_emissao IS NULL ";
                    somenteAtivos = " AND vai.ativo = '1' ";
                    break;

                case TipoSelect.SelectInclusaoDeAtividade:
                    somenteAtivos = " AND inc.ativo = '1' ";
                    dataEmissao = situacao > 1 ? " AND inc.data_emissao IS NOT NULL " : " AND inc.data_emissao IS NULL ";
                    break;

                case TipoSelect.SelectBaixaDeRT:
                    dataEmissao = dataEmissao.Replace("AND vas.data_emissao IS NULL", "");
                    dataEmissao = situacao > 1 ? " AND vab.data_emissao IS NOT NULL " : " AND vab.data_emissao IS NULL ";
                    somenteAtivos = " AND vab.ativo = '1' ";
                    break;

                case TipoSelect.SelectLicencas:
                    somenteAtivos = " AND vas.ativo = 'S' ";
                    dataEmissao = situacao > 1 ? " AND licenca.data_emissao IS NOT NULL " : " AND licenca.data_emissao IS NULL ";
                    somenteAtivos = " AND licenca.ativo = 'S' ";
                    break;
            }
            //SITUAÇÃO 4 >> FILTRO POR TODOS OS PROCESSOS
            var where = situacao == 4 ?
                 somenteAtivos + DefinePesquisaSomentePagos(CbProcPagos.Checked) + DefinePesquisaLancamentosEmAberto(CbProcEmAberto.Checked)
                : @" 
                    WHERE  not exists (SELECT 0 from vs_fiscalizacao vsf 
                                                WHERE vsf.id_processo = pro.id_processo
                                                AND vsf.data_conclusao IS NULL
                                                AND vsf.status_fiscalizacao in (" + statusFisc + @"))
                    AND vfisc.data_conclusao IS NOT NULL                    
                   " + somenteAtivos + @"
                    AND vfisc.status_fiscalizacao in (" + statusFisc + @")
                   " + DefinePesquisaControleDataRetirada(situacao) + " " + DefinePesquisaSomentePagos(CbProcPagos.Checked) + DefinePesquisaLancamentosEmAberto(CbProcEmAberto.Checked);

            where += dataEmissao;

            return @"
            INNER JOIN siatublu.processo pro
                ON pro.id_processo = vfisc.id_processo
            INNER JOIN SIATUBLU.VI_PESSOA_TODAS pt
                ON pt.ID_PESSOA = p.id_pessoa
            " + LigacaoDeControle(situacao) + @" join vs_controle_entrega_alvara controle
                ON controle.id_processo = vfisc.id_processo
            LEFT JOIN vs_alvara_sanitario alvara
                ON vfisc.id_processo = alvara.id_processo
            LEFT JOIN vs_licenca_transporte licenca
                ON vfisc.id_processo = licenca.id_processo "
                    + where;
        }



        public void CriaControle(ProcessoCDL processo, AlvaraSanitarioCDL alvara)
        {
            if (Singleton<VsControleEntregaAlvaraBLL>.Instance.ExisteControleParaProcesso(processo.Id))
                return;

            var controle = new VsControleEntregaAlvaraCDL();
            controle.Processo = processo;
            controle.DataRetirada = null;
            controle.DataAssinatura = null;
            controle.AlvaraSanitario = alvara;
            Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Processo " + processo.ToString() + " foi emitido, agora aguarda assinatura ou envio por email.", null);
            ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
            Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, 16587, 16587, "Encaminhado aguardando assinatura.");
        }

        public bool TaxasEmAberto(int idProcesso)
        {
            var taxas = Singleton<LancamentoSiatuBLL>.Instance.RetornaLancamentosPorProcesso(idProcesso);
            var retorno = false;

            foreach (var taxa in taxas)
            {
                if (taxa.LancamentoSituacao.Id == 1)
                {
                    retorno = true;
                }
            }

            return retorno;
        }

        protected void cbImprimirMult_Callback(object source, CallbackEventArgs e)
        {
            ITransaction trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                MultItensImpressao listItens = new MultItensImpressao();
                listItens.ListaBaixaRt = new List<int>();
                listItens.ListaAlvaraIncRt = new List<int>();
                listItens.ListaAlvaraBaixa = new List<int>();
                listItens.ListaAlvara = new List<int>();
                listItens.ListaLicen = new List<int>();
                listItens.ListaAlvaraBaixaRtAntiga = new List<int>();

                List<object> itensPrint = gvProcessos.GetSelectedFieldValues("ID_TIPO_PROCESSO", "ID_PROCESSO", "PROCESSO");

                //var idsProcessosQueMudaramRazao =
                //    hfListaContribuintesNovosValores.Contains("escolhas_razao_social") ?
                //    hfListaContribuintesNovosValores.Get("escolhas_razao_social").ToString().Split('|').ToList() :
                //    new List<string>();

                foreach (object[] items in itensPrint)
                {
                    int idTipoProc = Convert.ToInt32(items[0]);
                    int idProcesso = Convert.ToInt32(items[1]);

                    //var alterarRazaoSocial = false;

                    //var processoQueMudou = idsProcessosQueMudaramRazao.Where(item => item.StartsWith(idProcesso.ToString())).ToList();

                    //if (processoQueMudou.Any())
                    //    alterarRazaoSocial = processoQueMudou[0].ToString().Split(',')[1].Equals("1");

                    var proc = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                    var tpProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(idTipoProc);

                    //var str = Singleton<RotinasEnvioEmailVISA>.Instance.EntregaProcesso(proc, tpProc);
                    string processo = items[2].ToString();

                    if (TaxasEmAberto(idProcesso))
                    {
                        cbImprimirMult.JSProperties["cpMensagemErro"] = "O processo " + processo + " possui lançamentos em aberto.";
                        trans.Rollback();
                        return;
                    }

                    //var taxas = Singleton<LancamentoSiatuBLL>.Instance.RetornaLancamentosPorProcesso(idProcesso);
                    //foreach (var taxa in taxas)
                    //{
                    //    if (taxa.LancamentoSituacao.Id == 1)
                    //    {
                    //        cbImprimirMult.JSProperties["cpMensagemErro"] = "O processo " + processo + " possui lançamentos em aberto.";
                    //        trans.Rollback();
                    //        return;
                    //    }
                    //}


                    switch (idTipoProc)
                    {
                        case 2://alvara inicial
                        case 3://alv revalidacao
                        case 7://alvara baixa
                            var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                            if (alv.DataEmissao == null && alv.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial)
                            {
                                alv.DataEmissao = DateTime.Now;
                                if (alv.Hash == null)
                                    Singleton<AlvaraSanitarioBLL>.Instance.AtribuirHashParaAlvaraSanitario(alv);
                                var atosAlvara = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectAlvarasSanitariosAtos(alv.Id);
                                var validade = DateTime.MinValue;
                                foreach (var ato in atosAlvara.Select(c => c.Ato).Where(c => c.ValidadeAlvaraInicial > DateTime.MinValue))
                                {
                                    var dataAux = new DateTime(DateTime.Now.Year, ato.ValidadeAlvaraInicial.Month, ato.ValidadeAlvaraInicial.Day);

                                    if (validade == DateTime.MinValue)
                                        validade = dataAux;
                                    else if (dataAux < validade)
                                        validade = dataAux;
                                }

                                if (validade > DateTime.MinValue)
                                    if (DateTime.Now.AddDays(60) > validade)
                                        alv.DataValidade = validade.AddYears(1);
                                    else
                                        alv.DataValidade = validade;
                                else
                                {
                                    if (!idTipoProc.Equals(3) || (idTipoProc.Equals(3) && alv.AlvaraSanitarioAnterior == null))
                                    {
                                        DateTime dataVal = new DateTime();
                                        var dataAux = alv.DataEmissao.Value.AddYears(1);
                                        dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                        dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                        dataVal = dataVal.AddYears(dataAux.Year - 1);
                                        alv.DataValidade = dataVal;
                                    }
                                    else
                                    {
                                        DateTime dataVal = new DateTime();
                                        var dataAux = alv.AlvaraSanitarioAnterior.DataValidade.Value;
                                        dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                        dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                        dataVal = dataVal.AddYears(DateTime.Now.Year);
                                        alv.DataValidade = dataVal;
                                    }

                                    if (DateTime.Now.AddDays(60) > alv.DataValidade)
                                        alv.DataValidade = alv.DataValidade.Value.AddYears(1);

                                    //DateTime dataVal = new DateTime();
                                    //var dataAux = alv.DataEmissao.Value.AddYears(1);
                                    //dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                    //dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                    //dataVal = dataVal.AddYears(dataAux.Year - 1);
                                    //alv.DataValidade = dataVal;
                                }
                            }
                            else if (alv.DataEmissao == null)
                            {
                                alv.DataEmissao = DateTime.Now;
                                if (alv.Hash == null)
                                    Singleton<AlvaraSanitarioBLL>.Instance.AtribuirHashParaAlvaraSanitario(alv);

                                if (alv.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa && alv.AlvaraSanitarioAnterior != null)
                                {
                                    var alvAnterior = alv.AlvaraSanitarioAnterior;
                                    alvAnterior.Ativo = "N";
                                    alvAnterior.AlvaraSanitarioAtual = false;
                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvAnterior);
                                }

                            }

                            //if (alterarRazaoSocial)
                            //    alv.RazaoSocial = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);

                            var razSocPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);

                            if (!String.IsNullOrEmpty(razSocPessoa))
                                alv.RazaoSocial = razSocPessoa;

                            Singleton<AlvaraSanitarioBLL>.Instance.Update(alv);

                            //if (alv.DataValidade < DateTime.Now && alv.TipoProcesso.Id != 7 && alv.TipoProcesso.Id == 3)
                            //{
                            //    cbImprimirMult.JSProperties["cpMensagemErro"] = "O processo " + processo + " não será emitido pois está vencidos.";
                            //    trans.Rollback();
                            //    return;
                            //}
                            CriaControle(alv.Processo, alv);

                            if (idTipoProc.Equals(7))
                                listItens.ListaAlvaraBaixa.Add(alv.Id);
                            else
                                listItens.ListaAlvara.Add(alv.Id);

                            break;
                        case 10: var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(idProcesso);
                            if (inclusao != null)
                            {
                                /*if (inclusao.AlvaraSanitario.DataValidade < DateTime.Now)
                                {
                                    cbImprimirMult.JSProperties["cpMensagemErro"] = "O processo " + processo + " não será emitido pois está vencidos.";
                                    trans.Rollback();
                                    return;
                                }*/
                                if (inclusao.DataEmissao == null)
                                {
                                    inclusao.DataEmissao = DateTime.Now;
                                    inclusao.Situacao = EnumSituacaoInclusaoRT.Aprovado;

                                    //if (alterarRazaoSocial)
                                    //{
                                    //    var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);
                                    //    inclusao.AlvaraSanitario.RazaoSocial = razSocialPessoa;
                                    //    Singleton<AlvaraSanitarioBLL>.Instance.Update(inclusao.AlvaraSanitario);
                                    //}

                                    if (!inclusao.AlvaraSanitario.RazaoSocial.Equals(inclusao.AlvaraSanitario.Pessoa.Nome))
                                    {
                                        inclusao.AlvaraSanitario.RazaoSocial = inclusao.AlvaraSanitario.Pessoa.Nome;
                                        Singleton<AlvaraSanitarioBLL>.Instance.Update(inclusao.AlvaraSanitario);
                                    }

                                    Singleton<VsAlvaraSanitIncRtBLL>.Instance.Update(inclusao);
                                    var listIncTec = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(inclusao.Id);
                                    foreach (var tec in listIncTec)
                                    {
                                        AlvaraSanitarioTecnicoCDL alvTec = new AlvaraSanitarioTecnicoCDL();
                                        alvTec.Alvara = inclusao.AlvaraSanitario;
                                        alvTec.ResponsavelTecnico = tec.ResponsavelTecnico;
                                        Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(alvTec);
                                    }
                                }

                                if (inclusao.AlvaraSanitario.DataEmissao == null)
                                {
                                    var listIncTec = Singleton<VsAlvsanRespTecIncBLL>.Instance.RetornaTecnicosResponsaveis(inclusao.Id);
                                    foreach (var tec in listIncTec)
                                    {
                                        if (inclusao.AlvaraSanitario.AlvaraSanitarioAnterior == null)
                                        {
                                            cbImprimirMult.JSProperties["cpMensagemErro"] = "O alvará da petição de inclusão de responsável técnico ainda não foi emitido, e o mesmo não possui um alvará anterior.";
                                            trans.Rollback();
                                            return;
                                        }
                                        AlvaraSanitarioTecnicoCDL alvTec = new AlvaraSanitarioTecnicoCDL();
                                        alvTec.Alvara = inclusao.AlvaraSanitario.AlvaraSanitarioAnterior;
                                        alvTec.ResponsavelTecnico = tec.ResponsavelTecnico;
                                        Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(alvTec);
                                    }
                                    listItens.ListaAlvaraIncRt.Add(inclusao.AlvaraSanitario.AlvaraSanitarioAnterior.Id);
                                }
                                else
                                    listItens.ListaAlvaraIncRt.Add(inclusao.AlvaraSanitario.Id);

                                CriaControle(inclusao.Processo, inclusao.AlvaraSanitario);
                            }
                            else
                            {
                                var alvaraIncRt = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                                /*if (alvaraIncRt.DataValidade < DateTime.Now)
                                {
                                    cbImprimirMult.JSProperties["cpMensagemErro"] = "O processo " + processo + " não será emitido pois está vencidos.";
                                    trans.Rollback();
                                    return;
                                }*/
                                if (alvaraIncRt.DataEmissao == null)
                                {
                                    alvaraIncRt.DataEmissao = DateTime.Now;

                                    //if (alterarRazaoSocial)
                                    //    alvaraIncRt.RazaoSocial = Singleton<AlvaraSanitarioBLL>.Instance.RetornaRazaoSocialDoAlvaraSanitarioPorIdProcesso(idProcesso);

                                    var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);
                                    if (!alvaraIncRt.RazaoSocial.Equals(razSocialPessoa) && !String.IsNullOrEmpty(razSocialPessoa))
                                        alvaraIncRt.RazaoSocial = razSocialPessoa;

                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraIncRt);
                                    CriaControle(alvaraIncRt.Processo, alvaraIncRt);
                                }

                                listItens.ListaAlvara.Add(alvaraIncRt.Id);
                            }
                            break;
                        case 12:
                        case 21:
                        case 29:
                            var lic = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(idProcesso);
                            if (lic.DataEmissao == null && lic.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_inicial || lic.DataEmissao == null && lic.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao)
                            {
                                lic.DataEmissao = DateTime.Now;
                                if (lic.Hash == null)
                                    Singleton<LicencaTransporteBLL>.Instance.AtribuirHashParaLicencaTransporte(lic);

                                var atosLicenca = Singleton<LicencaTransporteAtoBLL>.Instance.RetornaAtosAtivosDoLicenca(lic.Id);
                                var validade = DateTime.MinValue;
                                foreach (var ato in atosLicenca.Select(c => c.Ato).Where(c => c.ValidadeAlvaraInicial > DateTime.MinValue))
                                {
                                    var dataAux = new DateTime(DateTime.Now.Year, ato.ValidadeAlvaraInicial.Month, ato.ValidadeAlvaraInicial.Day);

                                    if (validade == DateTime.MinValue)
                                        validade = dataAux;
                                    else if (dataAux < validade)
                                        validade = dataAux;
                                }

                                if (validade > DateTime.MinValue && lic.TipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_inicial)
                                {
                                    if (DateTime.Now.AddDays(60) > validade)
                                        lic.DataValidade = validade.AddYears(1);
                                    else
                                        lic.DataValidade = validade;
                                }
                                else
                                {
                                    if (!idTipoProc.Equals(29) || (idTipoProc.Equals(29) && lic.LicencaAnterior == null))
                                    {
                                        DateTime dataVal = new DateTime();
                                        var dataAux = lic.DataEmissao.Value.AddYears(1);
                                        dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                        dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                        dataVal = dataVal.AddYears(dataAux.Year - 1);
                                        lic.DataValidade = dataVal;
                                    }
                                    else
                                    {
                                        if (lic.LicencaAnterior.DataValidade == null)
                                        {
                                            cbImprimirMult.JSProperties["cpMensagemErro"] = "Atenção: O processo " + lic.Processo.ToString() + " não pode ser emitido pois o processo anterior " + lic.LicencaAnterior.Processo.ToString() + " ainda está aguardando emissão.";
                                            trans.Rollback();
                                            return;
                                        }

                                        DateTime dataVal = new DateTime();
                                        var dataAux = lic.LicencaAnterior.DataValidade.Value;
                                        dataVal = dataVal.AddDays(DateTime.DaysInMonth(dataAux.Year, dataAux.Month) - 1);
                                        dataVal = dataVal.AddMonths(dataAux.Month - 1);
                                        dataVal = dataVal.AddYears(DateTime.Now.Year);
                                        lic.DataValidade = dataVal;
                                    }

                                    if (DateTime.Now.AddDays(60) > lic.DataValidade)
                                        lic.DataValidade = lic.DataValidade.Value.AddYears(1);
                                }

                                //if (alterarRazaoSocial)
                                //    lic.RazaoSocial = Singleton<LicencaTransporteBLL>.Instance.RetornaRazaoSocialDaLicencDeTransportePorIdProcesso(idProcesso);

                                var razSocialPessoa = Singleton<LicencaTransporteBLL>.Instance.RetornaRazaoSocialDaLicencDeTransportePorIdProcesso(idProcesso);

                                if (!String.IsNullOrEmpty(razSocialPessoa))
                                    lic.RazaoSocial = razSocialPessoa;

                                Singleton<LicencaTransporteBLL>.Instance.Update(lic);

                                var controle = new VsControleEntregaAlvaraCDL();
                                controle.Processo = lic.Processo;
                                controle.DataRetirada = null;
                                controle.DataAssinatura = null;
                                Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
                                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Encaminhado aguardando assinatura.");
                            }
                            //else if (lic.DataValidade < DateTime.Now)
                            //{

                            //    cbImprimirMult.JSProperties["cpMensagemErro"] = "Esta licença não será emitido pois está vencida. Nº " + lic.Processo.ToString();
                            //    trans.Rollback();
                            //    return;
                            //}
                            else if (lic.DataEmissao == null)
                            {
                                lic.DataEmissao = DateTime.Now;

                                if (lic.Hash == null)
                                    Singleton<LicencaTransporteBLL>.Instance.AtribuirHashParaLicencaTransporte(lic);

                                //if (alterarRazaoSocial)
                                //    lic.RazaoSocial = Singleton<LicencaTransporteBLL>.Instance.RetornaRazaoSocialDaLicencDeTransportePorIdProcesso(idProcesso);

                                var razSocialPessoa = Singleton<LicencaTransporteBLL>.Instance.RetornaRazaoSocialDaLicencDeTransportePorIdProcesso(idProcesso);

                                if (!String.IsNullOrEmpty(razSocialPessoa))
                                    lic.RazaoSocial = razSocialPessoa;

                                Singleton<LicencaTransporteBLL>.Instance.Update(lic);

                                var controle = new VsControleEntregaAlvaraCDL();
                                controle.Processo = lic.Processo;
                                controle.DataRetirada = null;
                                controle.DataAssinatura = null;
                                Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controle);
                                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Encaminhado aguardando assinatura.");
                            }

                            listItens.ListaLicen.Add(lic.Id);
                            break;
                        case 42:
                            var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(idProcesso);
                            if (baixa != null)
                            {
                                if (baixa.DataEmissao == null)
                                {
                                    baixa.DataEmissao = DateTime.Now;
                                    baixa.Situacao = EnumSituacaoBaixaRT.Aprovado;

                                    if (baixa.Hash == null)
                                        Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.AtribuirHashParaBaixaRt(baixa);

                                    //if (alterarRazaoSocial)
                                    //{
                                    //    var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);
                                    //    baixa.AlvaraSanitario.RazaoSocial = razSocialPessoa;
                                    //    Singleton<AlvaraSanitarioBLL>.Instance.Update(baixa.AlvaraSanitario);
                                    //}

                                    if (!baixa.AlvaraSanitario.RazaoSocial.Equals(baixa.AlvaraSanitario.Pessoa.Nome))
                                    {
                                        baixa.AlvaraSanitario.RazaoSocial = baixa.AlvaraSanitario.Pessoa.Nome;
                                        Singleton<AlvaraSanitarioBLL>.Instance.Update(baixa.AlvaraSanitario);
                                    }

                                    Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.Update(baixa);
                                    var listBaixaTec = Singleton<VsAlvsanRespTecBaixaBLL>.Instance.RetornaTecnicosResponsaveis(baixa.Id);
                                    foreach (var tec in listBaixaTec)
                                    {
                                        Singleton<AlvaraSanitarioTecnicoBLL>.Instance.RemoverTecnicoAlvara(baixa.AlvaraSanitario.Id, tec.ResponsavelTecnico.Id);
                                    }


                                    CriaControle(baixa.Processo, baixa.AlvaraSanitario);
                                }

                                listItens.ListaBaixaRt.Add(baixa.Id);
                            }
                            else
                            {
                                var alvaraBaixaRt = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                                if (alvaraBaixaRt.DataEmissao == null)
                                {
                                    alvaraBaixaRt.DataEmissao = DateTime.Now;
                                    if (alvaraBaixaRt.Hash == null)
                                        Singleton<AlvaraSanitarioBLL>.Instance.AtribuirHashParaAlvaraSanitario(alvaraBaixaRt);

                                    //if (alterarRazaoSocial)
                                    //{
                                    //    var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);
                                    //    alvaraBaixaRt.RazaoSocial = razSocialPessoa;
                                    //    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraBaixaRt);
                                    //}

                                    var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);
                                    if (!alvaraBaixaRt.RazaoSocial.Equals(razSocialPessoa) && !String.IsNullOrEmpty(razSocialPessoa))
                                    {
                                        alvaraBaixaRt.RazaoSocial = razSocialPessoa;
                                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraBaixaRt);
                                    }

                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraBaixaRt);
                                    CriaControle(alvaraBaixaRt.Processo, alvaraBaixaRt);
                                }

                                listItens.ListaAlvaraBaixaRtAntiga.Add(alvaraBaixaRt.Id);
                            }
                            break;
                        case 61:
                            var inclusaoAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(idProcesso);
                            if (inclusaoAtiv != null)
                            {
                                var alvaraIncAtiv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(inclusaoAtiv.ProcessoOriginal.Id);

                                if (alvaraIncAtiv.DataEmissao == null)
                                {
                                    cbImprimirMult.JSProperties["cpMensagemErro"] = "Atenção: O processo " + inclusaoAtiv.Processo.ToString() + " não pode ser emitido pois o processo em que se está fazendo a inclusão ainda não foi emitido.";
                                    trans.Rollback();
                                    return;
                                }

                                if (inclusaoAtiv.DataEmissao == null)
                                {
                                    inclusaoAtiv.DataEmissao = DateTime.Now;
                                    Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.Update(inclusaoAtiv);
                                    /*if (alvaraIncAtiv.DataValidade < DateTime.Now)
                                    {
                                        cbImprimirMult.JSProperties["cpMensagemErro"] = "O processo " + processo + " não será emitido pois está vencidos.";
                                        trans.Rollback();
                                        return;
                                    }*/
                                    var novosAtos = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividadeAtivos(inclusaoAtiv.Id); // Pega os atos do processo de inclusao
                                    foreach (var ato in novosAtos)
                                    {
                                        var novoAlvAto = new AlvaraSanitarioAtoCDL();
                                        novoAlvAto.AlvaraSanitario = alvaraIncAtiv; // aqui pega o alvará do processo original
                                        novoAlvAto.Ato = ato.Ato;
                                        novoAlvAto.Qtde = ato.Quantidade;
                                        novoAlvAto.Status = 1;//ATIVO
                                        Singleton<AlvaraSanitarioAtoBLL>.Instance.Insert(novoAlvAto);// insere alvará ato como id do alvara sanitario original  >> fazendo merge
                                        CriaControle(inclusaoAtiv.Processo, alvaraIncAtiv);
                                    }
                                }

                                //if (alterarRazaoSocial)
                                //{
                                //    var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);
                                //    alvaraIncAtiv.RazaoSocial = razSocialPessoa;
                                //    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraIncAtiv);
                                //}

                                var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(inclusaoAtiv.ProcessoOriginal.Id);
                                if (!alvaraIncAtiv.RazaoSocial.Equals(razSocialPessoa) && !String.IsNullOrEmpty(razSocialPessoa))
                                {
                                    alvaraIncAtiv.RazaoSocial = razSocialPessoa;
                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraIncAtiv);
                                }

                                listItens.ListaAlvara.Add(alvaraIncAtiv.Id);
                            }
                            else
                            {
                                var alvIncAtiv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);

                                /*if (alvIncAtiv.DataValidade < DateTime.Now)
                                {
                                    cbImprimirMult.JSProperties["cpMensagemErro"] = "O processo " + processo + " não será emitido pois está vencidos.";
                                    trans.Rollback();
                                    return;
                                }*/

                                if (alvIncAtiv.DataEmissao == null)
                                {
                                    alvIncAtiv.DataEmissao = DateTime.Now;
                                    CriaControle(alvIncAtiv.Processo, alvIncAtiv);
                                }

                                //if (alterarRazaoSocial)
                                //{
                                //    var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);
                                //    alvIncAtiv.RazaoSocial = razSocialPessoa;
                                //    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvIncAtiv);
                                //}

                                var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(inclusaoAtiv.ProcessoOriginal.Id);
                                if (!alvIncAtiv.RazaoSocial.Equals(razSocialPessoa) && !String.IsNullOrEmpty(razSocialPessoa))
                                {
                                    alvIncAtiv.RazaoSocial = razSocialPessoa;
                                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvIncAtiv);
                                }

                                listItens.ListaAlvara.Add(alvIncAtiv.Id);
                            }
                            break;
                        case 102:

                            var solicitacaoSegundaVia = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(idProcesso);
                            solicitacaoSegundaVia.DataEmissao = DateTime.Now;
                            Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Update(solicitacaoSegundaVia);
                            CriaControle(solicitacaoSegundaVia.Processo, null);

                            var licencaSegundaVia = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(idProcesso);
                            licencaSegundaVia.DataEmissao = DateTime.Now;

                            if (licencaSegundaVia.Hash == null)
                                Singleton<LicencaTransporteBLL>.Instance.AtribuirHashParaLicencaTransporte(licencaSegundaVia);

                            var razSocial = Singleton<LicencaTransporteBLL>.Instance.RetornaRazaoSocialDaLicencDeTransportePorIdProcesso(idProcesso);

                            if (!String.IsNullOrEmpty(razSocial))
                                licencaSegundaVia.RazaoSocial = razSocial;

                            Singleton<LicencaTransporteBLL>.Instance.Update(licencaSegundaVia);

                            var controleEntrega = new VsControleEntregaAlvaraCDL();
                            controleEntrega.Processo = licencaSegundaVia.Processo;
                            controleEntrega.DataRetirada = null;
                            controleEntrega.DataAssinatura = null;
                            Singleton<VsControleEntregaAlvaraBLL>.Instance.Insert(controleEntrega);
                            ViProcessoERPCDL ERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controleEntrega.Processo.ChaveErpProtocolo);
                            Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controleEntrega.Processo.Id, int.Parse(ERP.DepartamentoOrigem), int.Parse(ERP.DepartamentoDestino), "Encaminhado aguardando assinatura.");

                            listItens.ListaLicen.Add(licencaSegundaVia.Id);

                            break;
                        case 123:
                            var solicitacao = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(idProcesso);
                            solicitacao.DataEmissao = DateTime.Now;
                            Singleton<VsSolicitacaoSegundaViaBLL>.Instance.Update(solicitacao);
                            CriaControle(solicitacao.Processo, null);
                            var alva = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(solicitacao.ProcessoOriginal.Id);

                            //if (alterarRazaoSocial)
                            //{
                            //    var razSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(idProcesso);
                            //    alva.RazaoSocial = razSocialPessoa;
                            //    Singleton<AlvaraSanitarioBLL>.Instance.Update(alva);
                            //}

                            var razaoSocialPessoa = Singleton<PessoaBLL>.Instance.RetornaNomePessoaPorIdProcessoAlvaraSanitario(solicitacao.ProcessoOriginal.Id);

                            if (!alva.RazaoSocial.Equals(razaoSocialPessoa) && !String.IsNullOrEmpty(razaoSocialPessoa))
                            {
                                alva.RazaoSocial = razaoSocialPessoa;
                                Singleton<AlvaraSanitarioBLL>.Instance.Update(alva);
                            }

                            if (idTipoProc.Equals(7))
                                listItens.ListaAlvaraBaixa.Add(alva.Id);
                            else
                                listItens.ListaAlvara.Add(alva.Id);
                            break;

                    }

                    Session["listaMult"] = listItens;

                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/EmissaoAlvara/MultImpressaoItens.aspx");

                }

                Master.MostrarAvisoCallback("O(s) processo(s) selecionado(s) está(ão) sendo processado. Em brave o(s) relatório(s) será(ão) baixado(s).",
                    source as ASPxCallback);
                trans.Commit();
                cbImprimirMult.JSProperties["cpMensagem"] = "Os processos foram enviados com sucesso.";

            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                cbImprimirMult.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao emitir os alvarás. Código do erro: " + token;
                trans.Rollback();
            }
        }

        protected void cbMultAssinatura_Callback(object source, CallbackEventArgs e)
        {
            var trans = Singleton<VsControleEntregaAlvaraBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                List<object> itens = gvProcessos.GetSelectedFieldValues("ID_PROCESSO");

                foreach (decimal item in itens)
                {
                    var idProcesso = int.Parse(item.ToString());
                    var proc = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                    Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(proc, "Processo " + proc.ToString() + " foi assinado e agora aguarda retirada.", null);
                    var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaUltimoControlePorProcesso(idProcesso);
                    if (controle == null)
                    {
                        CriaControle(proc, null);
                        controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaUltimoControlePorProcesso(idProcesso);
                    }
                    controle.DataAssinatura = DateTime.Now;
                    Singleton<VsControleEntregaAlvaraBLL>.Instance.Update(controle);
                    ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                    ViPessoaTodasCDL viPessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(processo.IdPessoa);

                    string[] destEmailComCont = new string[2];
                    string[] destEmailSemCont = new string[1];
                    destEmailComCont[0] = viPessoa.Email;
                    destEmailSemCont[0] = viPessoa.Email;
                    ViPessoaTodasCDL contador = new ViPessoaTodasCDL();
                    var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(processo.IdPessoa);

                    if (idContador > 0)
                    {
                        contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                        destEmailComCont[1] = contador.Email;
                    }

                    if (String.IsNullOrEmpty(destEmailComCont[0]) && String.IsNullOrEmpty(destEmailComCont[1]))
                    {
                        string telefone = "";

                        if (!String.IsNullOrEmpty(viPessoa.Telefone) && !String.IsNullOrEmpty(contador.Telefone))
                            telefone = viPessoa.Telefone + " ou " + contador.Telefone;
                        else if (!String.IsNullOrEmpty(viPessoa.Telefone))
                            telefone = viPessoa.Telefone;
                        else if (!String.IsNullOrEmpty(contador.Telefone))
                            telefone = contador.Telefone;

                        cbMultAssinatura.JSProperties["cpMensagemErro"] = "Os contatos deste alvará não possuem email, favor entrar em contato pelo telefone : " + telefone;
                    }
                    else
                    {
                        string htmlEmail = @"<html>
                                                <head>
                                                    <title>Minha primeira página CSS</title>
                                                    <style type='text/css'>
                                                        span {
                                                            color: black;
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        .nomeDocumento {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            text-decoration: underline;
                                                        }

                                                        .motivo {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        #dadosReq span {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            font-weight: bold;
                                                        }

                                                        #dadosReq {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                        }

                                                        .motivoTitulo {
                                                            font-family: Arial, sans-serif;
                                                            font-size: 12px;
                                                            font-weight: bold;
                                                        }
                                                </style>
                                            </head>
                                            <body>
                                                <span>
                                                    Prezado cidadão,
                                                </span>
                                                <br/>
                                                <br/>
                                                <span>O alvará sanitário peticionado através do protocolo " + processo.ToString() + @" em nome de " + viPessoa.Nome + @" já está 
                                                      disponível para retirada na Vigilância Sanitária de Blumenau. 
                                                </span>
                                                <br/>
                                                <br/>
                                                <span>Rua Alvin Schrader, 92 - Centro</span>
                                                <br/>
                                                <span>Blumenau - SC</span>
                                                <br/>
                                                <span>Telefone: (47) 3381-6230 </span>
                                             </body>
                                        </html>";

                        var retorno = FEESC.Framework.BLL.EmailService.Enviar(new FEESC.Framework.BLL.WSEmail.ParametroEnvioEmail
                        {
                            Assunto = "Alvará pronto para retirada",
                            Mensagem = htmlEmail,
                            Remetente = "egoverno@blumenau.sc.gov.br",
                            Destinatarios = String.IsNullOrEmpty(destEmailComCont[1]) ? destEmailSemCont : destEmailComCont,
                            Anexos = null
                        });


                        Console.WriteLine(retorno.Token.Token);

                        var retornoConsulta = FEESC.Framework.BLL.EmailService.ConsultarEnvioEmail(retorno.Token.Token);

                        Console.Write(retornoConsulta.Situacao);
                    }

                    ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, 16587, 16587, "Documento pronto. Aguardando retirada na vigilância sanitária.");
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                cbMultAssinatura.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao inserir a data de assinatura. Código do erro: " + token;
                trans.Rollback();
            }
        }

        protected void gvProcessos_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            if (e.VisibleIndex == -1)
                return;
            string processoId = gvProcessos.GetRowValues(e.VisibleIndex, "ID_PROCESSO").ToString();
            if (String.IsNullOrEmpty(processoId))
                return;

            var vencido = Convert.ToString(gvProcessos.GetRowValues(e.VisibleIndex, "DATA_VALIDADE"));
            if (!String.IsNullOrEmpty(vencido) && Convert.ToDateTime(vencido) < DateTime.Now)
                e.Row.BackColor = System.Drawing.Color.LightGoldenrodYellow;

            //processoId = Singleton<ClassUCrypt>.Instance.Encrypt(processoId);

            //var btnVisualizar = gvProcessos.FindRowCellTemplateControl(e.VisibleIndex, gvProcessos.Columns["Ação"] as GridViewDataColumn, "bntVisualizar") as ASPxButton;
            //btnVisualizar.ClientSideEvents.Click = @"function(s, e) {javascript:window.parent.CreateWindow('win_detalhes','Detalhes da emissão','Pages/EmitirProcesso/EmissaoDetalhes.aspx?idProcesso=" + processoId + "');}";
        }

        protected IList<string> TiposProcessosSelecionados(string filtroProcesso)
        {
            var tiposProcessosSelecionados = new List<string>();

            foreach (ListEditItem item in ListTipoProcesso.Items)
            {
                if (item.Selected && item.Value != null)
                {
                    tiposProcessosSelecionados.Add(item.Value.ToString());
                }
            }

            if (string.IsNullOrEmpty(filtroProcesso))
            {
                if (tiposProcessosSelecionados.Count == 0)
                {
                    tiposProcessosSelecionados.Add("1");
                    tiposProcessosSelecionados.Add("2");
                    tiposProcessosSelecionados.Add("3");
                    tiposProcessosSelecionados.Add("4");
                    tiposProcessosSelecionados.Add("5");
                }
            }
            else
            {
                if (tiposProcessosSelecionados.Count > 1 || tiposProcessosSelecionados.Count == 0)
                {
                    var tiposProcesso = RetornaTipoProcessoDoBanco(filtroProcesso);

                    switch (tiposProcesso.Id.ToString())
                    {
                        case "2":
                        case "3":
                        case "7":
                            tiposProcessosSelecionados.Add("1");
                            break;
                        case "10":
                            tiposProcessosSelecionados.Add("2");
                            break;
                        case "12":
                        case "21":
                        case "29":
                            tiposProcessosSelecionados.Add("5");
                            break;
                        case "42":
                            tiposProcessosSelecionados.Add("4");
                            break;
                        case "61":
                            tiposProcessosSelecionados.Add("3");
                            break;
                    }
                }
            }

            return tiposProcessosSelecionados;
        }

        protected TipoProcessoCDL RetornaTipoProcessoDoBanco(string filtroProcesso)
        {
            var numero = 0;
            var exercicio = 0;

            String[] substrings = filtroProcesso.Split('/');
            numero = Convert.ToInt32(substrings[0]);
            exercicio = Convert.ToInt32(substrings[1]);

            //return Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcesso(numero, exercicio);
            return Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(numero, exercicio);
        }


        protected void btnExportPdf_Click(object sender, EventArgs e)
        {
            gvProcessos.Columns["Ação"].Visible = false;
            gdExporter.WritePdfToResponse("Analises_de_documentacao", true);
            gvProcessos.Columns["Ação"].Visible = true;
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            gvProcessos.Columns["Ação"].Visible = false;
            gdExporter.WriteXlsToResponse("Analises_de_documentacao", true, new XlsExportOptionsEx { ExportType = ExportType.WYSIWYG });
            gvProcessos.Columns["Ação"].Visible = true;
        }

        protected void cbEnviaProcEmail_Callback(object source, CallbackEventArgs e)
        {
            MultItensImpressao listItens = new MultItensImpressao();
            listItens.ListaBaixaRt = new List<int>();
            listItens.ListaAlvaraIncRt = new List<int>();
            listItens.ListaAlvaraBaixa = new List<int>();
            listItens.ListaAlvara = new List<int>();
            listItens.ListaLicen = new List<int>();
            listItens.ListaAlvaraBaixaRtAntiga = new List<int>();

            List<object> itensPrint = gvProcessos.GetSelectedFieldValues("ID_TIPO_PROCESSO", "ID_PROCESSO", "PROCESSO");
            foreach (object[] items in itensPrint)
            {
                int idTipoProc = Convert.ToInt32(items[0]);
                int idProcesso = Convert.ToInt32(items[1]);

                var proc = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                var tpProc = Singleton<TipoProcessoBLL>.Instance.SelectByKey(idTipoProc);

                var str = Singleton<RotinasEnvioEmailVISA>.Instance.EntregaProcesso(proc, tpProc);
                if (str.Equals("Enviado com sucesso"))
                {
                    Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(proc, "O processo " + proc.ToString() + " foi emitido e enviado por email.", null);
                    var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaUltimoControlePorProcesso(idProcesso);
                    controle.DataAssinatura = DateTime.Now;
                    controle.NomePessoaRetirada = "Processo enviado por e-mail";
                    controle.DataRetirada = DateTime.Now;
                    Singleton<VsControleEntregaAlvaraBLL>.Instance.Update(controle);
                }
            }
        }

        protected void btnRetirar_Init(object sender, EventArgs e)
        {
            var btn = sender as ASPxButton;
            var container = btn.NamingContainer as GridViewDataItemTemplateContainer;

            if (container.VisibleIndex == -1)
                return;

            string processoId = gvProcessos.GetRowValues(container.VisibleIndex, "ID_PROCESSO").ToString();
            if (String.IsNullOrEmpty(processoId))
                return;

            var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.RetornaUltimoControlePorProcesso(Convert.ToInt32(processoId));
            if (controle == null)
            {
                btn.ClientVisible = false;
                return;
            }
            btn.ClientVisible = controle != null && controle.DataAssinatura != null && controle.DataRetirada == null;
            btn.ClientSideEvents.Click = "function(s, e){ hfIdCont.Set('idControle', " + controle.Id + "); popupRetirada.Show();}";
        }

        protected void cbGravarRet_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (hfIdCont.Contains("idControle") && hfIdCont.Get("idControle") != null)
            {
                var idContr = Convert.ToInt32(hfIdCont.Get("idControle"));
                var controle = Singleton<VsControleEntregaAlvaraBLL>.Instance.SelectByKey(idContr);

                controle.DataRetirada = (DateTime)dtDataRet.Value;
                controle.NomePessoaRetirada = tbNomeRet.Text;

                Singleton<VsControleEntregaAlvaraBLL>.Instance.Update(controle);
                Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(controle.Processo, "O processo " + controle.Processo.ToString() + " foi assinado e foi retirado no dia " + controle.DataRetirada + " por " + controle.NomePessoaRetirada, null);
                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(controle.Processo.ChaveErpProtocolo);
                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(controle.Processo.Id, 16587, 16587, "Documento retirado em " + String.Format("{0:dd/MM/yyyy}", (DateTime)dtDataRet.Value) + " por " + tbNomeRet.Text + ".");
            }
        }

        protected void verificaVencidos_Callback(object source, CallbackEventArgs e)
        {
            List<object> itensPrint = gvProcessos.GetSelectedFieldValues("ID_TIPO_PROCESSO", "ID_PROCESSO", "PROCESSO");
            foreach (object[] items in itensPrint)
            {
                int idTipoProc = Convert.ToInt32(items[0]);
                int idProcesso = Convert.ToInt32(items[1]);

                switch (idTipoProc)
                {
                    case 2:
                    case 3:
                    case 7:
                        var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(idProcesso);
                        if (alv.DataValidade < DateTime.Now)
                        {
                            verificaVencidos.JSProperties["cpExiste"] = "T";
                            return;
                        }
                        break;
                    case 12:
                    case 21:
                    case 29:
                        var lic = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(idProcesso);
                        if (lic.DataValidade < DateTime.Now)
                        {
                            verificaVencidos.JSProperties["cpExiste"] = "T";
                            return;
                        }
                        break;
                }
            }
        }

        protected void gvProcessos_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            var grid = sender as ASPxGridView;
            var id = Convert.ToInt32(grid.GetRowValues(e.ListSourceRowIndex, "ID_PROCESSO"));
            var pessoaId = Convert.ToInt32(grid.GetRowValues(e.ListSourceRowIndex, "ID_PESSOA"));

            if (e.Column.FieldName.Equals("SETOR"))
            {
                e.Value = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaListaNomesDoSetorPorProcesso(id);
            }

            if (e.Column.FieldName.Equals("ENDERECO"))
            {
                if (pessoaId != null && pessoaId > 0)
                    e.Value = Singleton<PessoaBLL>.Instance.MontaEndereco(pessoaId);
            }
        }

        protected void bntVisualizar_Init(object sender, EventArgs e)
        {
            var btnVisualizar = sender as ASPxButton;
            var container = btnVisualizar.NamingContainer as GridViewDataItemTemplateContainer;

            if (container.VisibleIndex == -1)
                return;

            string processoId = gvProcessos.GetRowValues(container.VisibleIndex, "ID_PROCESSO").ToString();
            if (String.IsNullOrEmpty(processoId))
                return;

            var horaClick = DateTime.Now.ToString("HH:mm:ss");

            processoId = Singleton<ClassUCrypt>.Instance.Encrypt(gvProcessos.GetRowValues(container.VisibleIndex, "ID_PROCESSO").ToString());
            btnVisualizar.ClientSideEvents.Click = @"function(s, e) {javascript:window.parent.CreateWindow('win_detalhes','Detalhes da emissão','Pages/EmitirProcesso/EmissaoDetalhes.aspx?horaclick=" + horaClick + "&idProcesso=" + processoId + "');}";

        }

    }

    class ProcessoSelecionadoImprimir
    {
        public int IdProcesso { get; set; }
        public int IdTipoProcesso { get; set; }
    }

    enum TipoSelect
    {
        SelectAlvara,
        SelectInclusaoDeRT,
        SelectInclusaoDeAtividade,
        SelectBaixaDeRT,
        SelectLicencas,
    }
}
using System;
using System.Drawing;
using System.Linq;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.Text;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using DevExpress.XtraPrinting.BarCode;
using System.Collections.Generic;

namespace FEESC.Report.Visa.AlvaraSanitario
{
    public partial class AlvaraSanitario : DevExpress.XtraReports.UI.XtraReport
    {
        public AlvaraSanitarioCDL AlvaraSanitarioCDL { get; set; }

        public AlvaraSanitario()
        {
            InitializeComponent();
        }

        public void GerarRelatorio()
        {
            bsAlvara.DataSource = AlvaraSanitarioCDL;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            List<string> listaNomes = new List<string>();
            var socios = string.Empty;

            foreach (var item in AlvaraSanitarioCDL.Pessoa.Socios)
            {
                if (item != null)
                    listaNomes.Add(item.Nome);
            }

            socios = string.Join("; ", listaNomes.ToArray<string>());

            xrLabelProp.Text = socios;

            var alv = (AlvaraSanitarioCDL)GetCurrentRow();
            var listAtos = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosAlvaraDoAlvara(alv.Id);

            string text = "";
            foreach (var ato in listAtos)
            {
                if (ato.Status == 3 || text.Contains(ato.Ato.Descricao))
                    continue;

                if (String.IsNullOrEmpty(text))
                    text = ato.Ato.Descricao;
                else
                    text += ", " + ato.Ato.Descricao;
            }

            //var ramos = string.Join("; ", AlvaraSanitarioCDL.Atos.Select(item => item.Descricao).ToArray<string>());
            xrLabelRamoAtiv.Text = text;

            if (AlvaraSanitarioCDL.DataValidade != null && AlvaraSanitarioCDL.DataValidade.HasValue)
                xrLabelPrazoValidade.Text = "Blumenau " + AlvaraSanitarioCDL.DataValidade.Value.ToString("dd 'de' MMMM 'de' yyyy");
            //if (AlvaraSanitarioCDL.DataEmissao != null && AlvaraSanitarioCDL.DataEmissao.HasValue)
            //    xrLabelDataAtual.Text = "Blumenau " + AlvaraSanitarioCDL.DataEmissao.Value.ToString("dd 'de' MMMM 'de' yyyy");

            xrLabelNomeFantasia.Text = string.IsNullOrEmpty(AlvaraSanitarioCDL.Pessoa.NomeFantasia) ? AlvaraSanitarioCDL.RazaoSocial : AlvaraSanitarioCDL.Pessoa.NomeFantasia;

            xrLabelProcNumero.Text = AlvaraSanitarioCDL.Processo.Numero + "/" + AlvaraSanitarioCDL.Processo.Exercicio;

            xrLabelResponsavel.Text = CriaParametrosListaResponsavel();

            PreencheEndereco();
        }

        private string CriaParametrosListaResponsavel()
        {
            StringBuilder sb = new StringBuilder();

            if (AlvaraSanitarioCDL.Tecnicos != null)
            {
                var tecs = AlvaraSanitarioCDL.Tecnicos.Distinct();
                foreach (var tecnico in tecs)
                {
                    sb.Append(tecnico.Pessoa.Nome);
                    if (!String.IsNullOrEmpty(tecnico.NroConselho) && tecnico.NroConselho != "0")
                    {
                        sb.Append(" - ");
                        if (tecnico.ConselhoTecnico != null)
                            sb.Append(tecnico.ConselhoTecnico.Sigla);
                        sb.Append(" ");
                        sb.Append(tecnico.NroConselho);
                    }
                    else
                    {
                        sb.AppendLine();
                    }
                    sb.Append("; ");
                }
            }

            return sb.ToString();
        }

        private void PreencheEndereco()
        {
            string logradouro = "", bairro = "", numero = "", complemento = "";

            if (AlvaraSanitarioCDL.ImovelUnidade != null)
            {
                logradouro = AlvaraSanitarioCDL.ImovelUnidade.Imovel.LogradouroImovel;
                numero = AlvaraSanitarioCDL.ImovelUnidade.Imovel.NumeroImovel;
                bairro = AlvaraSanitarioCDL.ImovelUnidade.Imovel.BairroImovel;
                complemento = AlvaraSanitarioCDL.ImovelUnidade.Imovel.ComplementoImovel;
            }
            else if (AlvaraSanitarioCDL.Pessoa.EnderecoFisico != null)
            {
                logradouro = AlvaraSanitarioCDL.Pessoa.Logradouro;
                numero = AlvaraSanitarioCDL.Pessoa.Numero;
                bairro = AlvaraSanitarioCDL.Pessoa.Bairro;
                complemento = AlvaraSanitarioCDL.Pessoa.Complemento;
            }


            xrLabelEndereco.Text = logradouro;
            xrLabelEnderecoNr.Text = numero;
            xrLabelBairro.Text = bairro;
            xrLabelComplemento.Text = complemento;
        }

        private void qrCode_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            qrCode.Text = "www.blumenau.sc.gov.br/cidadao/Pages/Visa/Peticoes/ConfirmaProcesso/ConfirmaProcesso.aspx?codigo=" + Convert.ToString(AlvaraSanitarioCDL.Hash);
        }
    }
}
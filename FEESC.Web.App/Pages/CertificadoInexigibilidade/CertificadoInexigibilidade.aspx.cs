using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Framework.DynamicFactory.Mensagens;
using NHibernate;
using FEESC.Model.CDL.Visa;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;

namespace Visa.Pages.CertificadoInexigibilidade
{
    public partial class CertificadoInexigibilidade : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (UcSelecaoPessoa1.Selecionado > 0)
                UcLookupProcesso1.ListaEntrada = Singleton<ProcessoBLL>.Instance.retornaProcesso(UcSelecaoPessoa1.Selecionado, 61569);

            if (UcSelecaoPessoaAtuante.Selecionado > 0)
            {
                UcLookupSelecaoAlvara1.ListaEntrada = Singleton<AlvaraSanitarioBLL>.Instance.SelectListaAlvaraPessoa(UcSelecaoPessoaAtuante.Selecionado);
            }
        }

        protected void btGravar_Click(object sender, EventArgs e)
        {
            if (UcSelecaoPessoa1.Selecionado <= 0)
            {
                DevExpressMessage.ShowMessage("Informe a empresa solicitante.");
                return;
            }

            if (UcLookupProcesso1.Selecionado == 0)
            {
                DevExpressMessage.ShowMessage("Informe o processo para qual será gerada a taxa.");
                return;
            }

            if (rbTipoCertificado.SelectedIndex == 1 && UcSelecaoPessoaAtuante.Selecionado <= 0)
            {
                DevExpressMessage.ShowMessage("Informe a empresa atuante.");
                return;
            }

            if (rbTipoCertificado.SelectedIndex == 1 && UcLookupSelecaoAlvara1.Selecionado <= 0) 
            {
                DevExpressMessage.ShowMessage("Informe o alvará da empresa atuante.");
                return;
            }

            AlvaraSanitarioCDL alvaraSanitario = null;
            if (rbTipoCertificado.SelectedIndex == 1)
                alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(UcLookupSelecaoAlvara1.Selecionado);

            ITransaction trans = Singleton<VsCertificadoInexigibilidadeBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var certificado = Singleton<VsCertificadoInexigibilidadeBLL>.Instance.inserirCertificadoInexigibilidade(
                        UcSelecaoPessoa1.Selecionado,
                        UcLookupProcesso1.Selecionado,//1532178 - Teste,
                        DateTime.Now,
                        Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(),
                        rbTipoCertificado.SelectedIndex == 0 ? EnumTipoCertificadoInexigibilidade.NaoPossuiCNAERelacionadoVisa : EnumTipoCertificadoInexigibilidade.TrabalhaEmLocalLicenciado,
                        alvaraSanitario
                    );

                Singleton<VsCertificadoInexigibilidadeBLL>.Instance.GerarLancamento(certificado, trans);

                btGravar.Enabled = false;
                trans.Commit();
                DevExpressMessage.ShowMessage("Taxa de Certificado de Inexigibilidade gravada com sucesso!");
            }
            catch (Exception ex)
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um problema ao gravar o Certificado de Inexigibilidade.");
            }
        }

        protected void rbTipoCertificado_ValueChanged(object sender, EventArgs e)
        {
            var visible = rbTipoCertificado.SelectedIndex == 1;

            ASPxLabelEmpAt.Visible = visible;
            ASPxLabelAlvara.Visible = visible;
            UcLookupSelecaoAlvara1.Visible = visible;
            UcSelecaoPessoaAtuante.Visible = visible;
        }
    }
}

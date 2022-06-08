using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ServicoVisa
{
    public class ArquivoDocumentoProcesso
    {
        public DateTime DataEnvio { get; set; }
        public DateTime DataDeferimento { get; set; }
        public int? IdArquivo { get; set; }
        public int? IdArquivoCMSDK { get; set; }
        public string DescricaoDeferimento { get; set; }
        public string NomeUsuarioDeferimento { get; set; }
        public string NomeUsuarioUpload { get; set; }


        public List<ArquivoDocumentoProcesso> BuscarArquivosPorDocumentoProcesso(int idDocumentoProcesso)
        {
            var listaArquivo = new List<ArquivoDocumentoProcesso>();
            var docs = Singleton<VsDocProcessoUploadBLL>.Instance.RetornarTodosDocProcUploadPorIdDocProcesso(idDocumentoProcesso);
            foreach (var item in docs)
            {
                var arqDoc = new ArquivoDocumentoProcesso();
                PopularArquivoDocumento(item, arqDoc);
                listaArquivo.Add(arqDoc);
            }
            return listaArquivo;
        }

        private void PopularArquivoDocumento(FEESC.Model.CDL.Visa.VsDocProcessoUploadCDL item, ArquivoDocumentoProcesso arqDoc)
        {
            if (item.Arquivo != null)
                arqDoc.IdArquivo = (int?)item.Arquivo.Id;

            if (item.Id_arquivoCmsdk > 0)
                arqDoc.IdArquivoCMSDK = item.Id_arquivoCmsdk;

            arqDoc.DataDeferimento = item.Data_deferimento;
            arqDoc.DataEnvio = item.Data_recebimento;
            arqDoc.DescricaoDeferimento = item.Descricao_deferido;
            var usuarioDeferimento = Singleton<UsuarioBLL>.Instance.SelectByKey(item.Id_usuario_deferimento);
            if (usuarioDeferimento != null)
            {
                arqDoc.NomeUsuarioDeferimento = usuarioDeferimento.Nome;
            }
            var usuarioUpload = Singleton<UsuarioBLL>.Instance.SelectByKey(item.Id_usuario_upload);
            if (usuarioUpload != null)
            {
                arqDoc.NomeUsuarioUpload = usuarioUpload.Nome;
            }
        }
        public ArquivoDocumentoProcesso BuscarArquivoPorDocumentoProcesso(int idDocumentoProcesso)
        {
            var arqDoc = new ArquivoDocumentoProcesso();
            var doc = Singleton<VsDocProcessoUploadBLL>.Instance.RetornaUltimoDocProcUploadPorIdDocProcesso(idDocumentoProcesso);
            PopularArquivoDocumento(doc, arqDoc);
            return arqDoc;
        }
    }
}
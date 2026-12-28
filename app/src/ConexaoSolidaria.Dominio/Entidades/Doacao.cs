using ConexaoSolidaria.Dominio.Excecoes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Dominio.Entidades;

public class Doacao
{
    public Guid Id { get; set; }
    public Guid CampanhaId { get; set; }
    public Guid DoadorId { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataDoacao { get; set; }
    public StatusDoacaoEnum StatusDoacao { get; set; }

private Doacao() { }

    public Doacao(Guid campanhaId,Guid doadorId, decimal valor, DateTime? dataDoacao = null)
    {
        if(valor <= 0)
        {
            throw new RegraNegocioException("O valor da doação deve ser maior que zero.");
        }
        Id = Guid.NewGuid();
        CampanhaId = campanhaId;
        DoadorId = doadorId;
        Valor = valor;
        DataDoacao = dataDoacao ?? DateTime.Today;
        StatusDoacao = StatusDoacaoEnum.EmProcessamento;
    }

    public Doacao(Guid campanhaId, Guid doadorId, decimal valorDoacao, StatusDoacaoEnum statusDoacao, DateTime dataDoacao)
    {
        CampanhaId = campanhaId;
        DoadorId = doadorId;
        Valor = valorDoacao;
        StatusDoacao = statusDoacao;
        DataDoacao = dataDoacao;
    }

    public void AprovarPagamento()
    {
        if (StatusDoacao != StatusDoacaoEnum.EmProcessamento)
            throw new RegraNegocioException("Status da doação não esta em processamento");

        StatusDoacao = StatusDoacaoEnum.Efetuada;
    }

    public void RecusarPagamento()
    {
        if (StatusDoacao != StatusDoacaoEnum.EmProcessamento)
            throw new RegraNegocioException("Status da doação não esta em processamento");

        StatusDoacao = StatusDoacaoEnum.Recusada;
    }

    public void CancelarPagamento()
    {
        if (StatusDoacao != StatusDoacaoEnum.EmProcessamento)
            throw new RegraNegocioException("Status da doação não esta em processamento");

        StatusDoacao = StatusDoacaoEnum.Cancelada;
    }


}

public enum StatusDoacaoEnum
{
    EmProcessamento = 0,
    Efetuada = 1,
    Recusada = 2,
    Cancelada = 3
}

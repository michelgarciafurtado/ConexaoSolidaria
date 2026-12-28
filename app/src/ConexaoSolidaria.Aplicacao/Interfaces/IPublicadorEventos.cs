using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Interfaces;

public interface IPublicadorEventos
{
    Task PublicarAsync<T>(
        T evento,
        string routingKey,
        CancellationToken ct = default
        ) where T:class;
}

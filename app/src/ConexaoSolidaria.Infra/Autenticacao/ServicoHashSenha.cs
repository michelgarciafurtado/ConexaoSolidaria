using ConexaoSolidaria.Aplicacao.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Infra.Autenticacao;

public class ServicoHashSenha : IServicoHashSenha
{
    private readonly PasswordHasher<object> _passwordHasher = new();
    private readonly object _usuario = new();
    public string GerarHash(string senha)
    {
        return _passwordHasher.HashPassword(_usuario, senha);
    }

    public bool VerificarSenha(string senha, string hash)
    {
        return _passwordHasher.VerifyHashedPassword(_usuario, hash, senha) == PasswordVerificationResult.Success;
    }
}

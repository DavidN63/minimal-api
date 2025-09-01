using MinimalApi.Dominio.Entidades;
using MinimalApi.DTOs;

namespace MinimalApi.Dominio.interfaces;

public interface IVeiculoServico
{
    void Incluir(Veiculo veiculo);
    void Atualizar(Veiculo veiculo);
    void Apagar(Veiculo veiculo);
    Veiculo? BuscaPorId(int id);

    List<Veiculo> Todos(int? pagina = 1, string? nome = null, string? marca = null);
}
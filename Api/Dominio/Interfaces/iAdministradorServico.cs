using MinimalApi.Dominio.Entidades;
using MinimalApi.DTOs;

namespace MinimalApi.Dominio.interfaces;

public interface IAdministradorServico

{
    Administrador? Login(LoginDTO loginDTO);
    Administrador Incluir(AdministradorDTO administradorDTO);

    Administrador? BuscaPorId(int id);
    List<Administrador> Todos(int? pagina);
    void Incluir(Administrador administrador);
}
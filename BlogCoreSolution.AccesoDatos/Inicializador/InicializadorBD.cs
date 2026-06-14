using BlogCoreSolution.AccesoDatos.Datos;
using BlogCoreSolution.Models;
using BlogCoreSolution.Utilidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogCoreSolution.AccesoDatos.Inicializador
{
    public class InicializadorBD : IInicializadorBD
    {
        private readonly ApplicationDbContext _bd;
        private readonly UserManager<AplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public InicializadorBD(ApplicationDbContext bd,
               UserManager<AplicationUser> userManager,
               RoleManager<IdentityRole> roleManager)
        {
            _bd = bd;
            _userManager = userManager;
            _roleManager = roleManager;

        }

        public void Inicializar()
        {
            try
            {
                if (_bd.Database.GetPendingMigrations().Count() > 0)
                {
                    _bd.Database.Migrate();
                }
            }
            catch (Exception)
            {
            }
            if (_bd.Roles.Any(ro => ro.Name == CNT.Administrador)) return;

            //Creacion de roles 

            _roleManager.CreateAsync(new IdentityRole(CNT.Administrador)).GetAwaiter().GetResult();
            _roleManager.CreateAsync(new IdentityRole(CNT.Registrado)).GetAwaiter().GetResult();
            _roleManager.CreateAsync(new IdentityRole(CNT.Clietnte)).GetAwaiter().GetResult();


            //Creacion de usuario inicial

            var resultado = _userManager.CreateAsync(new AplicationUser
            {
                UserName = "AdmiDeVerdad@gmail.com",
                Email = "AdmiDeVerdad@gmail.com",
                EmailConfirmed = true,
                Nombre = "bbbb",
                Direccion = "bbbbb",
                Ciudad = "bbbbb",
                Pais = "bbbbb"

            }, "Root14*").GetAwaiter().GetResult();

            var usuario = _userManager.FindByEmailAsync("AdmiDeVerdad@gmail.com")
                .GetAwaiter().GetResult();

            if (!resultado.Succeeded)
            {
                // Aquí puedes lanzar excepción o loggear el error
                throw new Exception(string.Join("|", resultado.Errors.Select(e => e.Description)));
            }

            if (usuario != null)
            {
                _userManager.AddToRoleAsync(usuario, CNT.Administrador).GetAwaiter().GetResult();
            }
        }
    }
}

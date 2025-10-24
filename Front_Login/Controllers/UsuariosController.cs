using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Front_Login.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Front_Login.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly HttpClient _httpClient;

        public UsuariosController()
        {
            _httpClient = new HttpClient();
        }

        // Acción para mostrar el formulario de creación
        public async Task<IActionResult> Create()
        {
            var roles = await GetRolesAsync(); // Cargar roles desde el API
            ViewBag.Roles = roles;
            return View(new Usuario());
        }

        // Acción para procesar el formulario
        [HttpPost]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string url_api = "http://localhost:8080/api/usuario";
                    string json = JsonConvert.SerializeObject(usuario);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await _httpClient.PostAsync(url_api, content);

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["SuccessMessage"] = "Usuario creado exitosamente";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error al crear el usuario");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error de conexión con el API");
                }
            }

            // Si hay errores, recargar los roles
            var roles = await GetRolesAsync();
            ViewBag.Roles = roles;
            return View(usuario);
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await GetUsuariosAsync();
            return View(usuarios);
        }

        public async Task<List<Usuario>> GetUsuariosAsync()
        {
            string url_api = "http://localhost:8080/api/usuario";
            List<Usuario> usuarios = new List<Usuario>();

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url_api);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    usuarios = JsonConvert.DeserializeObject<List<Usuario>>(json);
                }
            }
            catch (Exception ex)
            {
                // Log del error si tienes logging configurado
            }

            return usuarios;
        }

        // Nuevo método para obtener roles desde el API
        private async Task<List<Rol>> GetRolesAsync()
        {
            string url_api = "http://localhost:8080/api/roles"; // Ajusta la URL según tu API
            List<Rol> roles = new List<Rol>();

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url_api);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    roles = JsonConvert.DeserializeObject<List<Rol>>(json);
                }
            }
            catch (Exception ex)
            {
                // Log del error si tienes logging configurado
            }

            return roles;
        }
    }
}


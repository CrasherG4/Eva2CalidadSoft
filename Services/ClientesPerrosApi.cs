using System.Text.Json;
using System.Web;

namespace RazasPerrosApp.Servicios
{
    public class RazaResumen
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
    }

    public class RazaDetalle
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
        public Dictionary<string, string> AtributosExtra { get; set; } = new();
    }

    public class PaginaRazas
    {
        public List<RazaResumen> Razas { get; set; } = new();
        public int NumeroPagina { get; set; }
        public int TamanoPagina { get; set; }
        public bool HaySiguiente { get; set; }
        public bool HayAnterior { get; set; }
    }

    public class ClientePerrosApi
    {
        private readonly HttpClient _http;
        public ClientePerrosApi(IHttpClientFactory fabrica)
        {
            _http = fabrica.CreateClient("PerrosApi");
        }

        public async Task<PaginaRazas> ObtenerRazasAsync(int pagina = 1, int tamano = 10)
        {
            var url = $"breeds?page[number]={pagina}&page[size]={tamano}";
            using var resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();

            using var stream = await resp.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);
            var raiz = doc.RootElement;

            var resultado = new PaginaRazas { NumeroPagina = pagina, TamanoPagina = tamano };

            if (raiz.TryGetProperty("data", out var data))
            {
                foreach (var item in data.EnumerateArray())
                {
                    var id = item.GetProperty("id").GetString() ?? "";
                    var attr = item.GetProperty("attributes");
                    var nombre = attr.GetProperty("name").GetString() ?? "";
                    var desc = attr.TryGetProperty("description", out var d) ? d.GetString() : null;

                    resultado.Razas.Add(new RazaResumen { Id = id, Nombre = nombre, Descripcion = desc });
                }
            }

            if (raiz.TryGetProperty("links", out var links))
            {
                resultado.HaySiguiente = links.TryGetProperty("next", out var n) && !string.IsNullOrEmpty(n.GetString());
                resultado.HayAnterior = links.TryGetProperty("prev", out var p) && !string.IsNullOrEmpty(p.GetString());
            }

            return resultado;
        }

        public async Task<RazaDetalle?> ObtenerRazaAsync(string id)
        {
            using var resp = await _http.GetAsync($"breeds/{HttpUtility.UrlEncode(id)}");
            if (!resp.IsSuccessStatusCode) return null;

            using var stream = await resp.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            var data = doc.RootElement.GetProperty("data");
            var attr = data.GetProperty("attributes");

            var detalle = new RazaDetalle
            {
                Id = data.GetProperty("id").GetString() ?? "",
                Nombre = attr.GetProperty("name").GetString() ?? "",
                Descripcion = attr.TryGetProperty("description", out var d) ? d.GetString() : null
            };

            foreach (var prop in attr.EnumerateObject())
            {
                if (prop.Name is "name" or "description") continue;
                var valor = prop.Value.ValueKind switch
                {
                    JsonValueKind.String => prop.Value.GetString() ?? "",
                    JsonValueKind.Number => prop.Value.ToString(),
                    JsonValueKind.Array => string.Join(", ", prop.Value.EnumerateArray().Select(v => v.ToString())),
                    JsonValueKind.Object => string.Join(", ", prop.Value.EnumerateObject().Select(o => $"{o.Name}: {o.Value}")),
                    JsonValueKind.True => "Sí",
                    JsonValueKind.False => "No",
                    _ => ""
                };

                if (!string.IsNullOrEmpty(valor))
                {
                    var clave = char.ToUpper(prop.Name[0]) + prop.Name.Substring(1);
                    detalle.AtributosExtra[clave] = valor;
                }
            }

            return detalle;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;

namespace Práctica17
{
    public sealed class ClienteThingSpeak : IDisposable
    {
        private readonly HttpClient _http;
        private DateTimeOffset _proximoEnvio = DateTimeOffset.MinValue;

        public int SegundosRestantes => (int)Math.Max(0, Math.Ceiling(
            (_proximoEnvio - DateTimeOffset.UtcNow).TotalSeconds));

        public ClienteThingSpeak() : this(new HttpClient()) { }

        public ClienteThingSpeak(HttpClient http)
        {
            _http = http;
            _http.Timeout = TimeSpan.FromSeconds(20);
        }

        public async Task<long> EnviarAsync(string writeKey,
            int nivel, int temperatura, string estado)
        {
            if (string.IsNullOrWhiteSpace(writeKey))
                throw new ArgumentException("Escriba la Write API Key.");

            if (nivel < 0 || nivel > 100 || temperatura < 0 || temperatura > 100)
                throw new ArgumentOutOfRangeException(nameof(nivel),
                    "Nivel y temperatura deben estar entre 0 y 100.");

            if (SegundosRestantes > 0)
                throw new InvalidOperationException(
                    $"Espere {SegundosRestantes} segundos antes de enviar.");

            using (var datos = new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["api_key"] = writeKey.Trim(),
                    ["field1"] = nivel.ToString(CultureInfo.InvariantCulture),
                    ["field2"] = temperatura.ToString(CultureInfo.InvariantCulture),
                    ["status"] = estado
                }))
            {
                _proximoEnvio = DateTimeOffset.UtcNow.AddSeconds(20);
                try
                {
                    using (var respuesta = await _http.PostAsync(
                        "https://api.thingspeak.com/update", datos))
                    {
                        respuesta.EnsureSuccessStatusCode();
                        string texto = await respuesta.Content.ReadAsStringAsync();

                        if (!long.TryParse(texto.Trim(), NumberStyles.Integer,
                            CultureInfo.InvariantCulture, out long entrada) || entrada <= 0)
                        {
                            throw new InvalidOperationException(
                                "ThingSpeak no confirmó el registro. " +
                                "Revise la Write API Key y el intervalo de envío.");
                        }

                        return entrada;
                    }
                }
                finally
                {
                    // Se deja margen respecto del mínimo de la licencia gratuita.
                    _proximoEnvio = DateTimeOffset.UtcNow.AddSeconds(20);
                }
            }
        }

        public void Dispose() => _http.Dispose();
    }
}
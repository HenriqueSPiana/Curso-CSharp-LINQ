using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Linq.Modelos
{
    internal class Musica
    {
        [JsonPropertyName("song")]
        public string? Nome { get; set; }

        [JsonPropertyName("artist")]
        public string? Artista { get; set; }

        [JsonPropertyName("duration_ms")]
        public int? Duracao { get; set; }

        [JsonPropertyName("genre")]
        public string? Genero { get; set; }

        [JsonPropertyName("year")]
        public string? Ano { get; set; }

        [JsonPropertyName("key")]
        public int key { get; set; }

        public string Tonalidade
        {
            get
            {
                return tonalidades[key];
            }
        }

        [JsonIgnore]
        private readonly List<string> tonalidades = new List<string>
        {"C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B"};


        public void Exibir()
        {
            Console.WriteLine($"Nome - {Nome}");
            Console.WriteLine($"Artista - {Artista}");
            Console.WriteLine($"Duracao - {Duracao / 1000}");
            Console.WriteLine($"Genero - {Genero}");
            Console.WriteLine($"Ano - {Ano}");
            Console.WriteLine($"Tom - {Tonalidade}");

        }
    }
}
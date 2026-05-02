using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Linq.Exercicios
{
    public class Filme
    {

        [JsonPropertyName("year")]
        public string? Ano { get; set; }

        [JsonPropertyName("rank")]
        public string? Ranque { get; set; }


        [JsonPropertyName("title")]
        public string? Titulo { get; set; }

        [JsonPropertyName("crew")]
        public string? Diretor { get; set; }

        [JsonPropertyName("imDbRating")]
        public string? Nota { get; set; }


        public void Exibir()
        {
            Console.WriteLine($"Ano - {Ano}");
            Console.WriteLine($"Titulo - {Titulo}");
            Console.WriteLine($"Nota - {Nota}");
            Console.WriteLine($"Diretor - {Diretor}");
            Console.WriteLine($"Ranque - {Ranque}");

        }
    }
}
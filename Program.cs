using System;
using System.Collections.Generic;
using System.Linq; 

// PARTICIPANTE
class Participante
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Curso { get; set; }
}

// EVENTO
class Evento
{
    public string Nome { get; set; }
    public string Tipo { get; set; }
    public string Data { get; set; }
    public string Local { get; set; }
    public bool TemLibras { get; set; }
}

// INSCRIÇÃO
class Inscricao
{
    public Participante Participante { get; set; }
    public Evento Evento { get; set; }

    public void Confirmar()
    {
        Console.WriteLine("\n✅ Inscrição confirmada!");
        Console.WriteLine($"Participante: {Participante.Nome}");
        Console.WriteLine($"Evento: {Evento.Nome}");
    }
}

// CERTIFICADO
class Certificado
{
    public Participante Participante { get; set; }
    public Evento Evento { get; set; }

    public void Gerar()
    {
        Console.WriteLine("\n Certificado gerado com sucesso!");
        Console.WriteLine($"Participante: {Participante.Nome}");
        Console.WriteLine($"Evento: {Evento.Nome}");
        Console.WriteLine("Acessível em Libras ✅");
    }
}

// SISTEMA
class Program
{
    static void Main()
    {
        // PARTICIPANTE
        Participante p = new Participante
        {
            Nome = "Gustavo Henrique de Andrade Lima",
            Email = "gh760918@gmail.com",
            Curso = "TI"
        };

        // LISTA DE EVENTOS (🔥 MELHORADO)
        List<Evento> eventos = new List<Evento>
        {
            new Evento { Nome = "IA no Futuro", Tipo = "Palestra", Data = "Segunda 10:00", Local = "Auditório", TemLibras = true },
            new Evento { Nome = "Desenvolvimento Web", Tipo = "Minicurso", Data = "Terça 14:00", Local = "Auditório", TemLibras = true },
            new Evento { Nome = "Cyber Segurança", Tipo = "Workshop", Data = "Quinta 16:00", Local = "Auditório", TemLibras = true },
            new Evento { Nome = "Competição C#", Tipo = "Competição", Data = "Sábado 10:00", Local = "Lab 1", TemLibras = false }
        };

        // 🔥 LINQ - FILTRAR EVENTOS COM LIBRAS
        var eventosLibras = eventos.Where(e => e.TemLibras);

        Console.WriteLine("\n📢 Eventos com acessibilidade em Libras:");
        foreach (var e in eventosLibras)
        {
            Console.WriteLine($"- {e.Nome}");
        }

        // 🔥 LINQ - BUSCAR EVENTO ESPECÍFICO
        var eventoEscolhido = eventos.FirstOrDefault(e => e.Nome == "IA no Futuro");

        // INSCRIÇÃO
        Inscricao i = new Inscricao
        {
            Participante = p,
            Evento = eventoEscolhido
        };

        i.Confirmar();

        // CERTIFICADO
        Certificado c = new Certificado
        {
            Participante = p,
            Evento = eventoEscolhido
        };

        c.Gerar();

        // RESUMO
        Console.WriteLine("\n📋 Informações do Aluno");
        Console.WriteLine($"Nome: {p.Nome}");
        Console.WriteLine($"Email: {p.Email}");
        Console.WriteLine($"Evento inscrito: {eventoEscolhido.Nome}");
    }
}
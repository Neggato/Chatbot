using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Chatbot iniciado:");

            string mensagem = Console.ReadLine();

            if (mensagem == "Ola")
            {
                Console.WriteLine("Olá! Como posso ajudar você hoje?");
            }

            else if (mensagem == "Qual é o seu nome?")
            {
                Console.WriteLine("Eu sou um chatbot criado para responder suas perguntas.");
            }
            else
            {
                Console.WriteLine("Desculpe, não entendi sua mensagem. Por favor, tente novamente.");
            }
        }
    }
}
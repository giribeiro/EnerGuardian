using System;
using System.Collections.Generic;

namespace EnerGuardian
{
    public class ConsumoEnergetico
    {
        public int EquipamentoId { get; set; }
        public string NomeEquipamento { get; set; }
        public double ConsumoKWh { get; set; }
        public DateTime DataHora { get; set; }
    }

    public class Alerta
    {
        public int EquipamentoId { get; set; }
        public string Mensagem { get; set; }
        public DateTime DataHora { get; set; }
        public string Nivel { get; set; }
    }

    public class AlertaService
    {
        private readonly double limiteConsumoKWh;

        public AlertaService(double limite)
        {
            limiteConsumoKWh = limite;
        }

        public List<Alerta> VerificarConsumo(List<ConsumoEnergetico> registros)
        {
            var alertas = new List<Alerta>();

            foreach (var registro in registros)
            {
                if (registro.ConsumoKWh > limiteConsumoKWh)
                {
                    alertas.Add(new Alerta
                    {
                        EquipamentoId = registro.EquipamentoId,
                        Mensagem = $"Consumo anômalo detectado no equipamento {registro.NomeEquipamento}. " +
                                   $"Valor registrado: {registro.ConsumoKWh} kWh (limite: {limiteConsumoKWh} kWh).",
                        DataHora = DateTime.Now,
                        Nivel = "Crítico"
                    });

                    Console.WriteLine($"[ALERTA] {registro.NomeEquipamento} excedeu o limite de consumo!");
                }
            }

            return alertas;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var registros = new List<ConsumoEnergetico>
            {
                new ConsumoEnergetico { EquipamentoId = 1, NomeEquipamento = "Compressor A", ConsumoKWh = 120, DataHora = DateTime.Now },
                new ConsumoEnergetico { EquipamentoId = 2, NomeEquipamento = "Esteira B", ConsumoKWh = 80, DataHora = DateTime.Now },
                new ConsumoEnergetico { EquipamentoId = 3, NomeEquipamento = "Forno C", ConsumoKWh = 200, DataHora = DateTime.Now }
            };

            var alertaService = new AlertaService(limite: 100);
            var alertasGerados = alertaService.VerificarConsumo(registros);

            Console.WriteLine("\nResumo dos alertas gerados:");
            foreach (var alerta in alertasGerados)
            {
                Console.WriteLine($"[{alerta.DataHora}] {alerta.Mensagem} - Nível: {alerta.Nivel}");
            }
        }
    }
}
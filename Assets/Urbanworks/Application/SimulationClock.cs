using System;

namespace Urbanworks.Application
{
    // Relógio da sessão mostrado no HUD. Avança pelo tempo real multiplicado pela
    // velocidade, logo não depende de FPS nem de câmera. Nenhum sistema consome o
    // tempo ainda e ele não é persistido (UWR1 inalterado). O ritmo e a data
    // inicial são dev-default do laboratório, sem pretensão de calendário real.
    public sealed class SimulationClock
    {
        // dev-default: 1 minuto de jogo por segundo real na velocidade 1.
        public const double MinutesPerSecond=1;
        public static readonly int[] Speeds={0,1,2,3};

        public DateTime Now {get;private set;}
        public int Speed {get;private set;}=1;

        public SimulationClock(DateTime start){Now=start;}

        public void SetSpeed(int speed)
        {
            if(Array.IndexOf(Speeds,speed)<0)throw new ArgumentOutOfRangeException(nameof(speed));
            Speed=speed;
        }

        public void Advance(double realSeconds)
        {
            if(!(realSeconds>0) || double.IsInfinity(realSeconds) || Speed==0)return;
            // Limite por quadro: uma pausa longa do editor não salta horas de jogo.
            Now=Now.AddMinutes(Math.Min(realSeconds,.25)*MinutesPerSecond*Speed);
        }
    }
}

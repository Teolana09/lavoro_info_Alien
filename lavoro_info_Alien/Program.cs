using System.ComponentModel.Design;

namespace lavoro_info_Alien
{
    internal class Program
    {
        static int lancioDado()
        {
            Random dado = new Random();
            int risultato = dado.Next(1, 7); 
            return risultato;
        }
        static string SCpercorso(string[] stanze)
        {
            lancioDado();
            int passi = lancioDado();
            string stanzaRaggiunta;
            for (int i = 0; i < passi; i++)
            {
                



            }
            
            
            
        }
        static int cura(bool curatore)
        {
            int curaEffettuata = 0;
            if (curatore == true)
            {
                curaEffettuata = 20; //cura 20 punti vita
            }
            return curaEffettuata;
        }
        static int difesa(bool armaletale)
        {
            int difesaEffettuata = 0;
            if (armaletale == true)
            {
                difesaEffettuata = 30; //danneggia l'alieno di 30 punti vita
            }
            return difesaEffettuata;
        }
        static int cattura(bool cacciatore)
        {
            int catturaEffettuata = 0;
            if (cacciatore == true)
            {
                catturaEffettuata = 50; //cattura l'alieno riducendo la sua mobilità
            }
            return catturaEffettuata;
        }
        static int apriporte(bool scassaP)
        {
            int porteAperte = 0;
            if (scassaP == true)
            {
                porteAperte = 1; //può aprire porte bloccate
            }
            return porteAperte;
        }
        static int armaT(int armaT)
        {
            Random armaTrov = new Random();
            int armaTrovata = armaTrov.Next(0, 2);
            if (armaTrovata == 0)
            {
                armaT = 10; //arma trovata che infligge 10 punti danno
            }
            return armaT;


        }

        static void Main(string[] args)
        {
            string personaggio = "", stanza = "";
            string[]  stanze = { "Ponte di Comando Holo-Visivo", "Camera di Navigazione Quantistica", "Sala Motori a Fusione Oscura", "Laboratorio Xenobiologico", "Modulo di Criostasi Profonda", "Orto Idroponico Bioluminescente", "Sala Olistica di Rilassamento Neurale", "Armeria a Campo Magnetico", "Centro di Comando Droni", "Archivio di Memoria Cristallina", "Sala di Teletrasporto Molecolare", "Blocco Medico Rigenerativo", "Corridoio di Gravità Variabile", "Simulatore Ambientale Totale", "Cupola Stellare Panoramica", "Sala dei Reattori Antimateria", "Centro di Comunicazione Tachionica", "Quartieri dell’Equipaggio Modulari", "Santuario del Silenzio Cosmico", "Hangar Multifase" };
            int sceltapersonaggio = 0;
            bool scassaP = false, armaletale = false, curatore = false, cacciatore = false;
            bool morto = false, scappato = false, alienomorto = false;
            while (morto == false && scappato == false && alienomorto == false)
            {

                Console.WriteLine("La USCSS Covenant intercetta un misterioso segnale proveniente da un pianeta nascosto in una nebulosa. Oram, insieme a Daniels, Tennessee e Walter, scende a indagare.In una struttura aliena trovano delle uova. Oram ne osserva una da vicino… e un Facehugger gli balza sul volto.L’equipaggio corre alla nave e decolla in fretta, ma nella fuga la Covenant impatta contro una cintura di asteroidi. Le luci tremano, gli allarmi urlano.Nella sala medica, il corpo di Oram comincia a contorcersi. Qualcosa sta per nascere.");
                Console.WriteLine("------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------");
                Console.WriteLine("Benvenuto in Alien comenant la minaccia ");
                Console.WriteLine("in questo gioco dovrai raggiundere le varie stanze per trovare oggetti utili");
                Console.WriteLine("Se farai troppo rumore lo xenomorfo ti troverà e porra fine alle tue sofferenze");
                Console.WriteLine("Piano piano nel gioco dovrai sceglere dove andare ma solo se avrai la chiave, fai il percorso più corto possibile a mantieni al meglio l'equipaggio vivo");
                Console.WriteLine("non ti resta che scegliere il personaggio e giocare!");
                Console.WriteLine("------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------");
                Console.WriteLine("1. Tenente Mira Solenz\r\nRuolo: Pilota\r\n\r\n\r\nAbilità: Velocità, accesso a porte bloccate nei settori di comando\r\n\r\n\r\nCarattere: Fredda, razionale\r\n\r\n\r\nPunto debole: Bassa resistenza fisica");
                Console.WriteLine("------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------");
                Console.WriteLine("2. Dottor Elias Vern\r\nRuolo: Medico di bordo\r\n\r\n\r\nAbilità: Cura ferite, analisi biologiche rapide\r\n\r\n\r\nCarattere: Empatico, ma ansioso\r\n\r\n\r\nPunto debole: L’emotività può rallentarlo nelle decisioni");
                Console.WriteLine("------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------");
                Console.WriteLine("3. Ingegnere Karla Rens\r\nRuolo: Meccanica e manutenzione\r\n\r\n\r\nAbilità: Riparare sistemi, creare trappole contro l’alieno\r\n\r\n\r\nCarattere: Coraggiosa e determinata\r\n\r\n\r\nPunto debole: Rumorosa nei movimenti\r\n\r\n\r\n");
                Console.WriteLine("------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------");
                Console.WriteLine("4. Sergente Drax Morrow\r\nRuolo: Sicurezza\r\n\r\n\r\nAbilità: Forza fisica, uso di armi non letali\r\n\r\n\r\nCarattere: Protettivo, impulsivo\r\n\r\n\r\nPunto debole: L’impulsività può attirare la creatura\r\n\r\n\r\n");
                Console.WriteLine("------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------");
                Console.WriteLine("5. Analista Taryn Wells\r\nRuolo: Esperta in comunicazioni e sistemi informatici\r\n\r\n\r\nAbilità: Hackeraggio porte, attivazione manuale navicelle\r\n\r\n\r\nCarattere: Introversa, calcolatrice\r\n\r\n\r\nPunto debole: Scarsa resistenza allo stress\r\n\r\n\r\n");
                Console.WriteLine("------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------");

                sceltapersonaggio = Convert.ToInt32(Console.ReadLine());
                if (sceltapersonaggio == 1)
                {
                    Console.WriteLine("complimenti ha scelto : Tenente Mira Solenz");
                    scassaP = true;//apre le porte
                }
                else if (sceltapersonaggio == 2)
                {
                    Console.WriteLine("complimenti ha scelto : Dottor Elias Vern");
                    curatore = true;//cura i compagni feriti
                }
                else if (sceltapersonaggio == 3)
                {
                    Console.WriteLine("complimenti ha scelto : Ingegnere Karla Rens");
                    cacciatore = true;//può catturare l'alieno
                }
                else if (sceltapersonaggio == 4)
                {
                    Console.WriteLine("complimenti ha scelto : Sergente Drax Morrow");
                    armaletale = true;//può difendere dall'alieno
                }
                else if (sceltapersonaggio == 5)
                {
                    Console.WriteLine("complimenti ha scelto : Analista Taryn Wells");
                    scassaP = true;//apre le porte
                }
                string sceltaPercorso = SCpercorso(personaggio, scassaP, armaletale, curatore, cacciatore);
                if (sceltaPercorso == "Andare alla sala comandi")
                {
                    if (scassaP == true)
                    {
                        Console.WriteLine("ti sei diretto alla sala comandi");
                        stanza = "sala comandi";
                    }
                    else
                    {
                        Console.WriteLine("non hai la chiave per entrare in questa stanza");
                        stanza = "corridoio";
                    }

                }
                else if (sceltaPercorso == " Andare alla sala medica")
                {
                    Console.WriteLine("ti sei diretto alla sala medica");
                }
                else if (sceltaPercorso == " Andare al ponte di comando")
                {

                    Console.WriteLine("ti sei diretto al ponte di comando");
                }
                else if (sceltaPercorso == " Andare alla sala macchine")
                {
                    Console.WriteLine("ti sei diretto alla sala macchine");
                }
                else if (sceltaPercorso == " Andare alle capsule di emergenza")
                {
                    Console.WriteLine("ti sei diretto alle capsule di emergenza");
                }



            }
        }
    }
}

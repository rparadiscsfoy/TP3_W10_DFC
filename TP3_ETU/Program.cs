namespace TP3_ETU
{
    public class Program
    {

        // Sources des données
        public const string PLAYERS_FILE = "Files/Players.csv";
        public const string CLANS_FILE = "Files/Clans.csv";
        public const char FIELDS_SEPARATION_TOKEN = ',';
        public const char PLAYERS_SEPARATION_TOKEN = ';';

        // Types de clan : vous pourriez également essayer d'utiliser une enum.
        public const int EXPLORATION = 0;
        public const int COMBAT = 1;
        public const int TRADING = 2;
        public const int POLITICS = 3;
        public const int ALL = 4;

        public static void Main(string[] args)
        {
            // PROF : ce bout de code va effectuer le chargement au début de l'exécution de votre application si vous le laissez tel quel.
            List<string> allPlayers = ReadPlayersFromFile(PLAYERS_FILE);
            List<Clan> allClans = ReadClansFromFile(CLANS_FILE);

            // PROF : compléter le code nécessaire pour l'application ici


            // PROF : ce bout de code va effectuer la sauvegarde à la fin de l'exécution de votre application si vous le laissez tel quel.
            WriteClansToFile(CLANS_FILE, allClans);
            WriteFile(PLAYERS_FILE, allPlayers);
        }
        
        private static void WriteClansToFile(string fileName, List<Clan> allClans)
        {
            // À COMPLÉTER
        }

        private static List<string> ReadPlayersFromFile(string filename)
        {
            // À COMPLÉTER
            List<string> players = null;

            return players;
        }

        private static List<Clan> ReadClansFromFile(string fileName)
        {
            // À COMPLÉTER
            List<Clan> allClans = null;

            return allClans;
        }

        #region FILE ACCESS

        /// <summary>
        /// Lit un fichier texte et stocke une ligne par cellule de tableau.
        /// </summary>
        /// <param name="fileName">Nom du fichier à lire. Il doit être situé
        /// dans le dossier bin/Debug/net10.0</param>
        /// <param name="nbLinesMax">Nombres de lignes maximum qui pourront être lues dans le fichier</param>
        /// <returns>Un tableau des lignes lues</returns>
        public static List<string> ReadFile(string fileName)
        {
            StreamReader reader = new StreamReader(fileName, System.Text.Encoding.UTF8);
            List<string> allLines = new List<string>();
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                allLines.Add(line);
            }

            reader.Close();

            return allLines;
        }

        /// <summary>
        /// Écrit un fichier texte à partir d'un tableau de lignes.
        /// </summary>
        /// <param name="fileName">Nom du fichier à écrire. Il sera situé
        /// dans le dossier bin/Debug/net10.0</param>
        /// <param name="linesToWrite">Tableau contenant les lignes à écrire</param>
        public static void WriteFile(string fileName, List<string> linesToWrite)
        {
            StreamWriter writer = new StreamWriter(fileName, false, System.Text.Encoding.UTF8);

            for (int i = 0; i < linesToWrite.Count; i++)
            {
                writer.WriteLine(linesToWrite[i]);
            }

            writer.Close();
        }
        #endregion

    }
}
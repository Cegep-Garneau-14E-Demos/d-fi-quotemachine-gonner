using QuoteMachine_ExerciceGit;

Console.WriteLine("Bienvenue dans QuoteMachine!");
Console.WriteLine("Ce projet est collaboratif et utilise le GitHub Flow.");
Console.WriteLine("Développez une application console pour gérer et afficher des citations inspirantes.\n");
Console.WriteLine("Prochaines étapes : implémentez les fonctionnalités dans des branches distinctes.\n");
bool menu = true;
var manager = new QuoteManager();
string path = "citations.csv";

while (menu)
{
    Console.Clear();
    Console.WriteLine("\n=== Menu Principal ===");
    Console.WriteLine("PROJET GOONER");
    Console.WriteLine("========================\n");
    Console.WriteLine("1 : CTITATION AU HASARD");
    Console.WriteLine("2 : AJOUTER UNE CITATION");
    Console.WriteLine("3 : SORTIR\n");
    Console.Write("VOTRE CHOIX : ");
    int choix = Convert.ToInt32(Console.ReadLine());

    if (choix == 1)
        ShowRandomQuote(manager);

    if (choix == 2)
        AddNewQuote(manager);
    if (choix == 3)
        break;

    Console.WriteLine("\nRETOUR AU MENU ?");
    Console.WriteLine("1 : OUI");
    Console.WriteLine("2 : NON");

    menu = Convert.ToInt32(Console.ReadLine()) == 1;
}







static void ShowRandomQuote(QuoteManager manager)
{
    Console.WriteLine("[Simulation] Une citation aléatoire s’afficherait ici.");
    // Exemple futur : Console.WriteLine(manager.GetRandomQuote());
}

static void AddNewQuote(QuoteManager manager)
{
    Console.WriteLine("[Simulation] On ajouterait une nouvelle citation ici.");
    // Exemple futur :
    // Console.Write("Texte : ");
    // var texte = Console.ReadLine();
    // Console.Write("Auteur : ");
    // var auteur = Console.ReadLine();
    // manager.AddQuote(texte, auteur);
    // Console.WriteLine("Citation ajoutée !");
}

static void SaveQuotesToFile(QuoteManager manager)
{
    try
    {
        Console.WriteLine("[Simulation] On sauvegarderait les citations ici.");
        // Exemple futur :
        // manager.SaveToFile("citations.txt");
        //Console.WriteLine("Citations sauvegardées !");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur : {ex.Message}");
    }
}

static void LoadQuotesFromFile(QuoteManager manager)
{
    try
    {
        Console.WriteLine("[Simulation] On chargerait les citations ici.");
        // Exemple futur :
        // manager.LoadFromFile("citations.txt");
        //Console.WriteLine("Citations chargées !");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur : {ex.Message}");
    }
}


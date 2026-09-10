using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

public partial class MainVM : ObservableObject
{
    private string[] phrases = ["It is certain","Reply hazy, try again","Don’t count on it",
        "It is decidedly so","Ask again later","My reply is no",
        "Without a doubt","Better not tell you now","My sources say no",
        "Yes definitely","Cannot predict now","Outlook not so good",
        "You may rely on it","Concentrate and ask again","Very doubtful",
        "As I see it, yes", "Most likely", "Outlook good","Yes","Signs point to yes"];
    private int phrasesAmount;
    private Random rnd;

    [ObservableProperty]
    private string _currentPhrase;
    private string prevPhrase;
    public string CurentPhrase
    {
        get => _currentPhrase;
        set
        {
            SetProperty(ref _currentPhrase, value);
        }
    }

    public MainVM()
	{
        phrasesAmount = phrases.Length;
        rnd = new Random();
        CurentPhrase = "Roll to see text";
    }
    [RelayCommand]
    public void Roll()
    {
        string curentPhraseBeforeCheck = phrases[rnd.Next(phrasesAmount)];
        if (prevPhrase == curentPhraseBeforeCheck) Roll();
        else
        {
            prevPhrase = curentPhraseBeforeCheck;
            CurentPhrase = curentPhraseBeforeCheck;
        }
    }
}
